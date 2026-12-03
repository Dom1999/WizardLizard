using System.Globalization;
using LizardWizard.Shared.Models;
using LizardWizard.Shared.Services;

namespace LizardWizard.Shared.Tests.Services;

public class AgeCalculatorTests
{
    // DateOnly can't be used in attributes, so dates are passed as "yyyy-MM-dd" strings.
    private static DateOnly D(string value) => DateOnly.ParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture);

    // --- GetAge, exact precision -------------------------------------------------

    [Theory]
    [InlineData("2026-03-10", "2026-03-10", 0, 0, 0)]    // born today
    [InlineData("2024-05-20", "2026-03-10", 1, 9, 18)]   // worked example
    [InlineData("2024-05-20", "2026-03-19", 1, 9, 27)]   // day before a month birthday (28-day span)
    [InlineData("2024-05-20", "2026-03-20", 1, 10, 0)]   // month birthday: days back to 0
    [InlineData("2023-05-20", "2024-03-19", 0, 9, 28)]   // same, leap February (29-day span)
    [InlineData("2025-05-20", "2026-05-19", 0, 11, 29)]  // day before the first birthday
    [InlineData("2025-05-20", "2026-05-20", 1, 0, 0)]    // first birthday
    [InlineData("2025-12-15", "2026-01-14", 0, 0, 30)]   // across a year boundary
    public void GetAge_Exact_CountsYearsMonthsDays(string birth, string today, int years, int months, int days)
    {
        var age = AgeCalculator.GetAge(D(birth), EBirthDatePrecision.Exact, D(today));

        Assert.Equal((years, months, days), (age.Years, age.Months, age.Days));
    }

    [Theory]
    [InlineData("2024-02-29", "2025-02-27", 0, 11, 29)]  // leap-day birth, day before the birthday
    [InlineData("2024-02-29", "2025-02-28", 1, 0, 0)]    // birthday is 28 Feb in non-leap years
    [InlineData("2024-02-29", "2026-03-01", 2, 0, 1)]
    [InlineData("2024-02-29", "2028-02-29", 4, 0, 0)]    // real birthday in the next leap year
    [InlineData("2026-01-31", "2026-02-27", 0, 0, 27)]
    [InlineData("2026-01-31", "2026-02-28", 0, 1, 0)]    // 31 Jan + 1 month = 28 Feb
    [InlineData("2026-01-31", "2026-03-01", 0, 1, 1)]
    public void GetAge_Exact_ShortMonthsAndLeapDays(string birth, string today, int years, int months, int days)
    {
        var age = AgeCalculator.GetAge(D(birth), EBirthDatePrecision.Exact, D(today));

        Assert.Equal((years, months, days), (age.Years, age.Months, age.Days));
    }

    [Fact]
    public void GetAge_TotalMonths_MatchesYearsAndMonths()
    {
        var age = AgeCalculator.GetAge(D("2024-05-20"), EBirthDatePrecision.Exact, D("2026-03-10"));

        Assert.Equal(21, age.TotalMonths);
    }

    // --- GetAge, estimated precision ---------------------------------------------

    [Theory]
    [InlineData("2025-08-01", "2026-12-03", 1, 4)]
    [InlineData("2026-09-01", "2026-12-03", 0, 3)]
    public void GetAge_Month_DropsDays(string birth, string today, int years, int months)
    {
        var age = AgeCalculator.GetAge(D(birth), EBirthDatePrecision.Month, D(today));

        Assert.Equal((years, months, 0), (age.Years, age.Months, age.Days));
    }

    [Theory]
    [InlineData("2023-01-01", "2026-12-03", 3)]  // would be 3 y 11 m 2 d exactly
    [InlineData("2023-01-01", "2027-01-01", 4)]  // ticks over on 1 January
    public void GetAge_Year_DropsMonthsAndDays(string birth, string today, int years)
    {
        var age = AgeCalculator.GetAge(D(birth), EBirthDatePrecision.Year, D(today));

        Assert.Equal((years, 0, 0), (age.Years, age.Months, age.Days));
    }

    [Fact]
    public void GetAge_Year_TotalMonthsIsWholeYears()
    {
        var age = AgeCalculator.GetAge(D("2023-01-01"), EBirthDatePrecision.Year, D("2026-12-03"));

        Assert.Equal(36, age.TotalMonths);
    }

    [Theory]
    [InlineData(EBirthDatePrecision.Exact)]
    [InlineData(EBirthDatePrecision.Month)]
    [InlineData(EBirthDatePrecision.Year)]
    public void GetAge_KeepsPrecision(EBirthDatePrecision precision)
    {
        var age = AgeCalculator.GetAge(D("2024-05-01"), precision, D("2026-03-10"));

        Assert.Equal(precision, age.BirthDatePrecision);
    }

    [Fact]
    public void GetAge_FutureBirthDate_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            AgeCalculator.GetAge(D("2026-12-04"), EBirthDatePrecision.Exact, D("2026-12-03")));
    }

    [Fact]
    public void GetAge_UnknownPrecision_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            AgeCalculator.GetAge(D("2024-05-20"), (EBirthDatePrecision)99, D("2026-03-10")));
    }

    // --- Entering an estimate ----------------------------------------------------

    [Theory]
    [InlineData(15, "2026-12-03", "2025-09-01")]
    [InlineData(4, "2026-02-10", "2025-10-01")]   // across a year boundary
    [InlineData(1, "2026-03-31", "2026-02-01")]   // from a 31st into a short month
    [InlineData(0, "2026-12-03", "2026-12-01")]
    public void BirthDateFromMonths_IsFirstOfThatMonth(int months, string today, string expected)
    {
        Assert.Equal(D(expected), AgeCalculator.BirthDateFromMonths(months, D(today)));
    }

    [Theory]
    [InlineData(3, "2026-12-03", "2023-01-01")]
    [InlineData(0, "2026-12-03", "2026-01-01")]
    [InlineData(2, "2024-02-29", "2022-01-01")]
    public void BirthDateFromYears_IsFirstOfJanuary(int years, string today, string expected)
    {
        Assert.Equal(D(expected), AgeCalculator.BirthDateFromYears(years, D(today)));
    }

    [Fact]
    public void BirthDateFromMonths_Negative_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => AgeCalculator.BirthDateFromMonths(-1, D("2026-12-03")));
    }

    [Fact]
    public void BirthDateFromYears_Negative_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => AgeCalculator.BirthDateFromYears(-1, D("2026-12-03")));
    }

    // Entered estimate, shown the same day, gives back what was typed.
    [Theory]
    [InlineData(15, "2026-12-03", 1, 3)]
    [InlineData(4, "2026-02-10", 0, 4)]
    [InlineData(1, "2026-03-31", 0, 1)]
    public void EnteredMonths_ShowsSameAge(int enteredMonths, string today, int years, int months)
    {
        var birth = AgeCalculator.BirthDateFromMonths(enteredMonths, D(today));
        var age = AgeCalculator.GetAge(birth, EBirthDatePrecision.Month, D(today));

        Assert.Equal((years, months), (age.Years, age.Months));
    }

    [Theory]
    [InlineData(3, "2026-12-03")]
    [InlineData(1, "2026-01-01")]
    public void EnteredYears_ShowsSameAge(int enteredYears, string today)
    {
        var birth = AgeCalculator.BirthDateFromYears(enteredYears, D(today));
        var age = AgeCalculator.GetAge(birth, EBirthDatePrecision.Year, D(today));

        Assert.Equal(enteredYears, age.Years);
    }

    // --- Life stage limits -------------------------------------------------------

    [Theory]
    [InlineData(ESpecies.LeopardGecko, 4, 12)]
    [InlineData(ESpecies.BeardedDragon, 4, 18)]
    public void LifeStageLimits_HaveDesignValues(ESpecies species, int juvenileFrom, int adultFrom)
    {
        Assert.Equal((juvenileFrom, adultFrom),
            (LifeStageLimits.JuvenileFromMonths(species), LifeStageLimits.AdultFromMonths(species)));
    }

    [Fact]
    public void LifeStageLimits_UnknownSpecies_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => LifeStageLimits.JuvenileFromMonths((ESpecies)99));
        Assert.Throws<ArgumentOutOfRangeException>(() => LifeStageLimits.AdultFromMonths((ESpecies)99));
    }
}
