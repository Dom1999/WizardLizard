# LizardWizard

<!--
Guidance for AI assistants working in this repo. Loaded at the start of every session.
Keep it under a page: short, specific, and only what an assistant can't work out from the code.
The HTML comments are prompts for you; delete each one as you fill its section in.
-->

## What this is

Offline-first care tracker for leopard geckos and bearded dragons: reptile
profiles, feeding (with supplements), weight and poop logs, and optional
schedules, shown on a day/week/month calendar.
Phase 1 = .NET MAUI app (Android primary, Windows for dev). Phase 2 = optional
self-hosted server (REST API, sync/backup, local AI care assistant).

**Design:** `docs/data-model.md` defines the data model and behaviour. Read it
before changing models, storage or schedule logic, and update it when a decision changes.

## Project layout

- `src/LizardWizard.Shared/` — plain net10.0 library: domain models, business
  logic, interfaces. NO MAUI references (the Phase 2 server will reuse it).
- `src/LizardWizard.App/` — .NET MAUI UI: pages, view models, platform code,
  storage implementation.
- `tests/LizardWizard.Shared.Tests/` — xUnit tests for Shared.
- `docs/` — design documents.

## Commands

- Build: `dotnet build`
- Test: `dotnet test`
- Test with a failure list: `.\scripts\test.ps1` — normal `dotnet test` output, then every failure as
  one line (`[FAILED] File.cs (assert line) - [InlineData(...)](its line) - Got: x Expected: y`) and a summary.
  `-Filter "FullyQualifiedName~WeightConverter"` narrows the run. Keep each `[InlineData]` on one line
  so the script can map cases to source lines.
- Run (Windows): `dotnet build src/LizardWizard.App -t:Run -f net10.0-windows10.0.19041.0`
- Run (Android): `dotnet build src/LizardWizard.App -t:Run -f net10.0-android`
  (emulator running or device connected)

## Architecture rules

- MVVM. Pages hold no logic; view models live in App, logic lives in Shared.
- Dependencies point one way: App → Shared, never the reverse.
- Register services in `MauiProgram.cs` and use constructor injection.
- Storage sits behind an interface in Shared (e.g. `IFeedingRepository`) so the
  Phase 2 sync can slot in without touching UI.

## Data conventions

- Local storage: SQLite via sqlite-net-pcl (App only). Models in Shared are plain domain classes; App has separate storage classes and maps between them.
- IDs are GUIDs, not auto-increment ints (needed for Phase 2 sync).
- Every entity has `CreatedAtUtc` / `UpdatedAtUtc`; deletes are soft (`IsDeleted`).
- Log and schedule dates are `DateOnly` in the user's local time; timestamps are UTC.
- Foods and supplements are picked from catalogs, no free text. Food quantities are optional integers.
- Weight is stored as integer milligrams.
- Enum values are explicit and never changed or reused.
- Logs and schedules are separate: no stored link between a log entry and a scheduled item.

## Code style

- File-scoped namespaces, nullable enabled, async all the way (no `.Result` / `.Wait()`).

## Workflow

<!-- How you want changes made: branch naming, commit size and message style,
     when to ask before acting, what "done" means (builds, tests pass, ...). -->

- Do not commit anything and/or push any changes yourself
- Do not Modify SQL database without approval
- When updating data in "src/LizardWizard.Shared/" recomend tests to be added

## Do not

- Add MAUI or platform packages to Shared.
- Add network calls in Phase 1. The app must work fully offline.
- Change `ApplicationId` once it's set (Android treats it as a new app and the data is lost).
- Commit signing keystores or secrets.

## Current focus

Phase 1, following the build order in `docs/data-model.md`: profiles and notes,
feeding, weight and poop, calendar, schedules, notifications.
Out of scope for now: server, sync, AI assistant, iOS/Mac, and everything listed
as deferred in the design document.

## Domain notes

- Common feeders: crickets, dubia roaches, mealworms, superworms, waxworms (treat only).
  Bearded dragons also eat leafy greens, vegetables and fruit.
- Supplements: calcium with D3, calcium without D3, multivitamin, multivitamin with D3;
  the dusting schedule varies by age.
- Users set their own schedules; the app gives no dosing advice.
- Leopard geckos: juveniles feed daily, adults every 2–3 days (TODO: confirm against your care guide).
- Life stage age limits in the design document are unchecked placeholders (TODO: confirm).
