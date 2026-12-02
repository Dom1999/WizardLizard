<#
.SYNOPSIS
    Runs dotnet test with its normal output, then lists the failures together at the end,
    one line each, followed by a summary:

    [FAILED] <TestClass>.cs (<assert line>) - <InlineData case, or the method name>(<its line>) - Got: <actual> Expected: <expected>
    Test summary: total: 49, failed: 4, succeeded: 45, skipped: 0, duration: 0,6s

.PARAMETER Filter
    Passed to dotnet test --filter, e.g. -Filter "FullyQualifiedName~WeightConverter".

.EXAMPLE
    .\scripts\test.ps1
    .\scripts\test.ps1 -Filter "FullyQualifiedName~WeightConverter"
#>
param(
    [string]$Filter
)

$ErrorActionPreference = 'Stop'

$root = Split-Path -Parent $PSScriptRoot
$testsDir = Join-Path $root 'tests'
$resultsDir = Join-Path ([System.IO.Path]::GetTempPath()) ('lizardwizard-tests-' + [guid]::NewGuid())

$testArgs = @('test', $root, '--logger', 'trx;LogFileName=results.trx', '--results-directory', $resultsDir)
if ($Filter) { $testArgs += @('--filter', $Filter) }

# Normal dotnet test output goes straight to the console. If the script's output is redirected,
# Windows PowerShell turns dotnet's stderr ([FAIL] lines) into errors, so don't stop on them.
$ErrorActionPreference = 'Continue'
& dotnet @testArgs
$dotnetExit = $LASTEXITCODE
$ErrorActionPreference = 'Stop'

$trxFiles = @(Get-ChildItem -Path $resultsDir -Filter '*.trx' -Recurse -ErrorAction SilentlyContinue)
if ($trxFiles.Count -eq 0) {
    # Build failed or nothing ran; dotnet already printed why.
    exit $dotnetExit
}

# --- Source lookup -----------------------------------------------------------

$sourceFiles = Get-ChildItem -Path $testsDir -Filter '*.cs' -Recurse |
    Where-Object { $_.FullName -notmatch '\\(obj|bin)\\' }
$sourceCache = @{}

function Find-ClassSource([string]$className) {
    if ($sourceCache.ContainsKey($className)) { return $sourceCache[$className] }
    $found = $null
    foreach ($file in $sourceFiles) {
        $lines = [System.IO.File]::ReadAllLines($file.FullName)
        foreach ($line in $lines) {
            if ($line -match "\bclass\s+$className\b") {
                $found = @{ Name = $file.Name; Lines = $lines }
                break
            }
        }
        if ($found) { break }
    }
    $sourceCache[$className] = $found
    return $found
}

# Splits "a, \"b, c\", d" on commas that are not inside quotes.
function Split-Arguments([string]$text) {
    $parts = @()
    $current = ''
    $inQuotes = $false
    for ($i = 0; $i -lt $text.Length; $i++) {
        $c = $text[$i]
        if ($c -eq '"' -and ($i -eq 0 -or $text[$i - 1] -ne '\')) { $inQuotes = -not $inQuotes }
        if ($c -eq ',' -and -not $inQuotes) {
            $parts += $current.Trim()
            $current = ''
        }
        else {
            $current += $c
        }
    }
    if ($current.Trim() -ne '') { $parts += $current.Trim() }
    return $parts
}

# Makes a source literal and an xUnit display value comparable.
function Normalize-Value([string]$value) {
    $v = $value.Trim()
    if ($v.StartsWith('"')) { return $v }
    $v = $v -replace '_', ''
    $v = $v -replace '^\(\w+\)', ''              # (EWeightUnit)99 -> 99
    if ($v -match '^[A-Za-z_][\w]*\.(\w+)$') { $v = $Matches[1] }  # EFoodUnit.Count -> Count
    $v = $v -replace '(?<=\d)[MmDdFfLl]$', ''    # 1.5M -> 1.5
    return $v.ToLowerInvariant()
}

function Test-ValuesMatch([string[]]$source, [string[]]$display) {
    if ($source.Count -ne $display.Count) { return $false }
    for ($i = 0; $i -lt $source.Count; $i++) {
        $s = Normalize-Value $source[$i]
        $d = Normalize-Value $display[$i]
        if ($d.EndsWith('...')) {
            # xUnit shortens long strings in the display name.
            if (-not $s.StartsWith($d.Substring(0, $d.Length - 3))) { return $false }
        }
        elseif ($s -ne $d) { return $false }
    }
    return $true
}

# Returns @{ Line = <n>; Case = <InlineData text or $null> }
function Find-TestLocation($source, [string]$method, [string]$argsText) {
    $lines = $source.Lines
    $methodIndex = -1
    for ($i = 0; $i -lt $lines.Count; $i++) {
        if ($lines[$i] -match "\b(void|Task)\s+$method\s*\(") { $methodIndex = $i; break }
    }
    if ($methodIndex -lt 0) { return @{ Line = '?'; Case = $null } }
    if (-not $argsText) { return @{ Line = $methodIndex + 1; Case = $null } }

    # Display values: "mg: 45500, unit: Gram" -> 45500, Gram
    $display = @(Split-Arguments $argsText | ForEach-Object { $_ -replace '^\w+:\s*', '' })

    # Walk up over the attributes above the method.
    for ($i = $methodIndex - 1; $i -ge 0; $i--) {
        $trimmed = $lines[$i].Trim()
        if ($trimmed -match '^\[InlineData\((.*)\)\]') {
            $sourceValues = @(Split-Arguments $Matches[1])
            if (Test-ValuesMatch $sourceValues $display) {
                $case = $trimmed -replace '\s*//.*$', ''
                return @{ Line = $i + 1; Case = $case }
            }
        }
        elseif ($trimmed -eq '' -or $trimmed.StartsWith('[') -or $trimmed.StartsWith('//')) { continue }
        else { break }
    }
    return @{ Line = $methodIndex + 1; Case = "($argsText)" }
}

# --- Report ------------------------------------------------------------------

$passed = 0
$failed = 0
$skipped = 0
$duration = [TimeSpan]::Zero
$rows = @()

foreach ($trx in $trxFiles) {
    [xml]$xml = Get-Content -Path $trx.FullName -Raw -Encoding UTF8

    $times = $xml.TestRun.Times
    if ($times.start -and $times.finish) {
        $duration += ([DateTimeOffset]::Parse($times.finish) - [DateTimeOffset]::Parse($times.start))
    }

    $classById = @{}
    foreach ($def in $xml.TestRun.TestDefinitions.UnitTest) {
        $classById[$def.id] = $def.TestMethod.className
    }

    foreach ($result in @($xml.TestRun.Results.UnitTestResult)) {
        if ($result.outcome -eq 'Passed') { $passed++; continue }
        if ($result.outcome -ne 'Failed') { $skipped++; continue }
        $failed++

        $fullClass = $classById[$result.testId]
        $className = ($fullClass -split '\.')[-1]

        $name = $result.testName
        if ($name.StartsWith("$fullClass.")) { $name = $name.Substring($fullClass.Length + 1) }
        $method = $name
        $argsText = $null
        $paren = $name.IndexOf('(')
        if ($paren -ge 0) {
            $method = $name.Substring(0, $paren)
            $argsText = $name.Substring($paren + 1, $name.Length - $paren - 2)
        }

        $source = Find-ClassSource $className
        if ($source) {
            $location = Find-TestLocation $source $method $argsText
            $fileName = $source.Name
        }
        else {
            $location = @{ Line = '?'; Case = $null }
            $fileName = "$className.cs"
        }

        # Line of the failing assert: the first stack frame in this test file.
        $assertLine = '?'
        $stackTrace = [string]$result.Output.ErrorInfo.StackTrace
        $escapedFile = [regex]::Escape($fileName)
        $frame = [regex]::Match($stackTrace, "$escapedFile`:line (\d+)")
        if ($frame.Success) { $assertLine = $frame.Groups[1].Value }

        # Values from the assert message, e.g. "Expected: 350000" / "Actual: 3500002".
        $message = [string]$result.Output.ErrorInfo.Message
        $expected = $null
        $actual = $null
        $match = [regex]::Match($message, '(?m)^\s*Expected:\s*(.+?)\s*$')
        if ($match.Success) { $expected = $match.Groups[1].Value }
        $match = [regex]::Match($message, '(?m)^\s*Actual:\s*(.+?)\s*$')
        if ($match.Success) { $actual = $match.Groups[1].Value }

        $caseText = $method
        if ($location.Case) { $caseText = $location.Case }

        $text = "$fileName ($assertLine) - $caseText($($location.Line))"
        if ($actual -or $expected) {
            $text += ' -'
            if ($actual) { $text += " Got: $actual" }
            if ($expected) { $text += " Expected: $expected" }
        }

        $sortLine = 0
        if ($location.Line -is [int]) { $sortLine = $location.Line }

        $rows += [pscustomobject]@{ File = $fileName; Line = $sortLine; Text = $text }
    }
}

Remove-Item -Path $resultsDir -Recurse -Force -ErrorAction SilentlyContinue

Write-Host ''
foreach ($row in ($rows | Sort-Object File, Line)) {
    Write-Host '[FAILED] ' -ForegroundColor Red -NoNewline
    Write-Host $row.Text
}

$total = $passed + $failed + $skipped
$seconds = $duration.TotalSeconds.ToString('0.0', [System.Globalization.CultureInfo]::CurrentCulture)

Write-Host 'Test summary: ' -NoNewline
Write-Host "total: $total, " -NoNewline
if ($failed -gt 0) { Write-Host "failed: $failed" -ForegroundColor Red -NoNewline }
else { Write-Host "failed: $failed" -NoNewline }
Write-Host ', ' -NoNewline
Write-Host "succeeded: $passed" -ForegroundColor Green -NoNewline
Write-Host ', ' -NoNewline
if ($skipped -gt 0) { Write-Host "skipped: $skipped" -ForegroundColor Yellow -NoNewline }
else { Write-Host "skipped: $skipped" -NoNewline }
Write-Host ", duration: ${seconds}s"

if ($failed -gt 0) { exit 1 }
exit $dotnetExit
