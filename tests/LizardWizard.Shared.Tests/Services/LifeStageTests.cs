using System.Globalization;
using LizardWizard.Shared.Models;
using LizardWizard.Shared.Services;

namespace LizardWizard.Shared.Tests.Services;

public class LifeStageTests
{
    private static DateOnly D(string value) => DateOnly.ParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static readonly DateOnly Today = new(2026, 12, 3);

    private static ReptileProfile NewReptile(ESpecies species) => new()
    {
        Name = "Test",
        Species = species,
        Status = EStatus.Alive,
    };

    // --- GetLifeStage: boundaries from the design doc ---------------------------

    [Theory]
    [InlineData(ESpecies.LeopardGecko, 0, ELifeStage.Baby)]
    [InlineData(ESpecies.LeopardGecko, 3, ELifeStage.Baby)]
    [InlineData(ESpecies.LeopardGecko, 4, ELifeStage.Juvenile)]
    [InlineData(ESpecies.LeopardGecko, 11, ELifeStage.Juvenile)]
    [InlineData(ESpecies.LeopardGecko, 12, ELifeStage.Adult)]
    [InlineData(ESpecies.LeopardGecko, 120, ELifeStage.Adult)]
    [InlineData(ESpecies.BeardedDragon, 0, ELifeStage.Baby)]
    [InlineData(ESpecies.BeardedDragon, 3, ELifeStage.Baby)]
    [InlineData(ESpecies.BeardedDragon, 4, ELifeStage.Juvenile)]
    [InlineData(ESpecies.BeardedDragon, 17, ELifeStage.Juvenile)]
    [InlineData(ESpecies.BeardedDragon, 18, ELifeStage.Adult)]
    [InlineData(ESpecies.BeardedDragon, 120, ELifeStage.Adult)]
    public void GetLifeStage_UsesSpeciesLimits(ESpecies species, int ageInMonths, ELifeStage expected)
    {
        Assert.Equal(expected, AgeCalculator.GetLifeStage(species, ageInMonths));
    }

    [Fact]
    public void GetLifeStage_UnknownSpecies_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => AgeCalculator.GetLifeStage((ESpecies)99, 6));
    }

    // --- GetCurrentLifeStage: from the birth date --------------------------------

    [Theory]
    [InlineData(ESpecies.LeopardGecko, "2026-08-04", ELifeStage.Baby)]      // 3 m 29 d
    [InlineData(ESpecies.LeopardGecko, "2026-08-03", ELifeStage.Juvenile)]  // exactly 4 m
    [InlineData(ESpecies.LeopardGecko, "2025-12-04", ELifeStage.Juvenile)]  // 11 m 29 d
    [InlineData(ESpecies.LeopardGecko, "2025-12-03", ELifeStage.Adult)]     // exactly 12 m
    [InlineData(ESpecies.BeardedDragon, "2025-06-04", ELifeStage.Juvenile)] // 17 m 29 d
    [InlineData(ESpecies.BeardedDragon, "2025-06-03", ELifeStage.Adult)]    // exactly 18 m
    public void GetCurrentLifeStage_ExactBirthDate_IsCalculated(ESpecies species, string birth, ELifeStage expected)
    {
        var reptile = NewReptile(species);
        reptile.BirthDate = D(birth);
        reptile.BirthDatePrecision = EBirthDatePrecision.Exact;

        Assert.Equal(expected, AgeCalculator.GetCurrentLifeStage(reptile, Today));
    }

    [Fact]
    public void GetCurrentLifeStage_MonthPrecision_UsesWholeMonths()
    {
        // "about 4 months" entered today.
        var reptile = NewReptile(ESpecies.LeopardGecko);
        reptile.BirthDate = AgeCalculator.BirthDateFromMonths(4, Today);
        reptile.BirthDatePrecision = EBirthDatePrecision.Month;

        Assert.Equal(ELifeStage.Juvenile, AgeCalculator.GetCurrentLifeStage(reptile, Today));
    }

    [Fact]
    public void GetCurrentLifeStage_YearPrecision_UsesWholeYears()
    {
        // "about 1 year" entered today: 12 months for the life stage, even though the 1 January
        // anchor is 23 months back. A dragon is therefore still Juvenile.
        var reptile = NewReptile(ESpecies.BeardedDragon);
        reptile.BirthDate = AgeCalculator.BirthDateFromYears(1, Today);
        reptile.BirthDatePrecision = EBirthDatePrecision.Year;

        Assert.Equal(ELifeStage.Juvenile, AgeCalculator.GetCurrentLifeStage(reptile, Today));
    }

    [Fact]
    public void GetCurrentLifeStage_MovesOnAsTimePasses()
    {
        var reptile = NewReptile(ESpecies.LeopardGecko);
        reptile.BirthDate = D("2026-09-01");
        reptile.BirthDatePrecision = EBirthDatePrecision.Exact;

        Assert.Equal(ELifeStage.Baby, AgeCalculator.GetCurrentLifeStage(reptile, D("2026-12-31")));
        Assert.Equal(ELifeStage.Juvenile, AgeCalculator.GetCurrentLifeStage(reptile, D("2027-01-01")));
        Assert.Equal(ELifeStage.Adult, AgeCalculator.GetCurrentLifeStage(reptile, D("2027-09-01")));
    }

    // --- GetCurrentLifeStage: manual stage and missing data ----------------------

    [Theory]
    [InlineData(ELifeStage.Baby)]
    [InlineData(ELifeStage.Juvenile)]
    [InlineData(ELifeStage.Adult)]
    public void GetCurrentLifeStage_ManualStageOnly_ReturnsIt(ELifeStage stage)
    {
        var reptile = NewReptile(ESpecies.LeopardGecko);
        reptile.LifeStage = stage;
        reptile.LifeStageSetOn = D("2026-10-01");

        Assert.Equal(stage, AgeCalculator.GetCurrentLifeStage(reptile, Today));
    }

    [Fact]
    public void GetCurrentLifeStage_BothSet_BirthDateWins()
    {
        // The validator should prevent this; if it happens, the calculated stage is used.
        var reptile = NewReptile(ESpecies.LeopardGecko);
        reptile.BirthDate = D("2024-01-01");
        reptile.BirthDatePrecision = EBirthDatePrecision.Exact;
        reptile.LifeStage = ELifeStage.Baby;

        Assert.Equal(ELifeStage.Adult, AgeCalculator.GetCurrentLifeStage(reptile, Today));
    }

    [Fact]
    public void GetCurrentLifeStage_Neither_Throws()
    {
        var reptile = NewReptile(ESpecies.LeopardGecko);

        Assert.Throws<InvalidOperationException>(() => AgeCalculator.GetCurrentLifeStage(reptile, Today));
    }

    [Fact]
    public void GetCurrentLifeStage_BirthDateWithoutPrecision_FallsBackToManualStage()
    {
        var reptile = NewReptile(ESpecies.LeopardGecko);
        reptile.BirthDate = D("2024-01-01");
        reptile.LifeStage = ELifeStage.Juvenile;

        Assert.Equal(ELifeStage.Juvenile, AgeCalculator.GetCurrentLifeStage(reptile, Today));
    }

    [Fact]
    public void GetCurrentLifeStage_BirthDateWithoutPrecision_NoManualStage_Throws()
    {
        var reptile = NewReptile(ESpecies.LeopardGecko);
        reptile.BirthDate = D("2024-01-01");

        Assert.Throws<InvalidOperationException>(() => AgeCalculator.GetCurrentLifeStage(reptile, Today));
    }

    // --- NeedsLifeStageConfirmation ----------------------------------------------
    // Intervals: Baby 3 months, Juvenile 6 months, Adult never.

    private static ReptileProfile ManualStage(ELifeStage? stage, string? setOn)
    {
        var reptile = NewReptile(ESpecies.LeopardGecko);
        reptile.LifeStage = stage;
        reptile.LifeStageSetOn = setOn is null ? null : D(setOn);
        return reptile;
    }

    [Theory]
    [InlineData(ELifeStage.Baby, "2026-06-15", "2026-06-15", false)]      // set today
    [InlineData(ELifeStage.Baby, "2026-06-15", "2026-09-14", false)]      // day before due
    [InlineData(ELifeStage.Baby, "2026-06-15", "2026-09-15", true)]       // due day (3 months)
    [InlineData(ELifeStage.Baby, "2026-06-15", "2026-12-03", true)]       // overdue
    [InlineData(ELifeStage.Juvenile, "2026-06-15", "2026-12-14", false)]  // day before due
    [InlineData(ELifeStage.Juvenile, "2026-06-15", "2026-12-15", true)]   // due day (6 months)
    [InlineData(ELifeStage.Juvenile, "2026-08-31", "2027-02-27", false)]  // 31 Aug + 6 months = 28 Feb
    [InlineData(ELifeStage.Juvenile, "2026-08-31", "2027-02-28", true)]
    public void NeedsConfirmation_AfterInterval(ELifeStage stage, string setOn, string today, bool expected)
    {
        var reptile = ManualStage(stage, setOn);

        Assert.Equal(expected, AgeCalculator.NeedsLifeStageConfirmation(reptile, D(today)));
    }

    [Theory]
    [InlineData("2020-01-01")]
    [InlineData(null)]
    public void NeedsConfirmation_Adult_Never(string? setOn)
    {
        var reptile = ManualStage(ELifeStage.Adult, setOn);

        Assert.False(AgeCalculator.NeedsLifeStageConfirmation(reptile, Today));
    }

    [Theory]
    [InlineData(ELifeStage.Baby)]
    [InlineData(ELifeStage.Juvenile)]
    public void NeedsConfirmation_SetOnMissing_AsksOnce(ELifeStage stage)
    {
        var reptile = ManualStage(stage, null);

        Assert.True(AgeCalculator.NeedsLifeStageConfirmation(reptile, Today));
    }

    [Fact]
    public void NeedsConfirmation_WithBirthDate_Never()
    {
        var reptile = ManualStage(ELifeStage.Baby, "2020-01-01");
        reptile.BirthDate = D("2026-10-01");
        reptile.BirthDatePrecision = EBirthDatePrecision.Exact;

        Assert.False(AgeCalculator.NeedsLifeStageConfirmation(reptile, Today));
    }

    [Theory]
    [InlineData(EStatus.Deceased)]
    [InlineData(EStatus.Rehomed)]
    public void NeedsConfirmation_NotAlive_Never(EStatus status)
    {
        var reptile = ManualStage(ELifeStage.Baby, "2020-01-01");
        reptile.Status = status;

        Assert.False(AgeCalculator.NeedsLifeStageConfirmation(reptile, Today));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("2020-01-01")]
    public void NeedsConfirmation_NoStage_Never(string? setOn)
    {
        var reptile = ManualStage(null, setOn);

        Assert.False(AgeCalculator.NeedsLifeStageConfirmation(reptile, Today));
    }
}
