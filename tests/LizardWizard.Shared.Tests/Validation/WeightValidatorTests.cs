using System.Globalization;
using LizardWizard.Shared.Models;
using LizardWizard.Shared.Validation;

namespace LizardWizard.Shared.Tests.Validation;

public class WeightValidatorTests
{
    private static readonly DateOnly Today = new(2026, 12, 3);

    private static DateOnly D(string value) => DateOnly.ParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static WeightEntry Valid() => new()
    {
        ReptileId = Guid.NewGuid(),
        Date = Today,
        WeightInMg = 45_000,
        WeightUnit = EWeightUnit.Gram,
    };

    private static ValidationResult Validate(WeightEntry entry) => WeightValidator.Validate(entry, Today);

    private static void AssertSingleError(WeightEntry entry, string property)
    {
        var error = Assert.Single(Validate(entry).Errors);
        Assert.Equal(property, error.Property);
    }

    [Theory]
    [InlineData(EWeightUnit.Milligram)]
    [InlineData(EWeightUnit.Gram)]
    [InlineData(EWeightUnit.Kilogram)]
    [InlineData(EWeightUnit.Ounce)]
    [InlineData(EWeightUnit.Pound)]
    public void EveryUnit_IsValid(EWeightUnit unit)
    {
        var entry = Valid();
        entry.WeightUnit = unit;

        Assert.True(Validate(entry).IsValid);
    }

    [Fact]
    public void ReptileId_Empty_Fails()
    {
        var entry = new WeightEntry
        {
            ReptileId = Guid.Empty,
            Date = Today,
            WeightInMg = 45_000,
            WeightUnit = EWeightUnit.Gram,
        };

        AssertSingleError(entry, nameof(WeightEntry.ReptileId));
    }

    [Theory]
    [InlineData("2020-01-01")]
    [InlineData("2026-12-03")]
    public void Date_TodayOrEarlier_IsValid(string date)
    {
        var entry = Valid();
        entry.Date = D(date);

        Assert.True(Validate(entry).IsValid);
    }

    [Fact]
    public void Date_Tomorrow_Fails()
    {
        var entry = Valid();
        entry.Date = D("2026-12-04");

        AssertSingleError(entry, nameof(WeightEntry.Date));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2_000_000_000)]
    public void Weight_WithinLimits_IsValid(int milligrams)
    {
        var entry = Valid();
        entry.WeightInMg = milligrams;

        Assert.True(Validate(entry).IsValid);
    }

    [Theory]
    [InlineData(int.MinValue)]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(2_000_000_001)]
    [InlineData(int.MaxValue)]
    public void Weight_OutsideLimits_Fails(int milligrams)
    {
        var entry = Valid();
        entry.WeightInMg = milligrams;

        AssertSingleError(entry, nameof(WeightEntry.WeightInMg));
    }

    [Fact]
    public void WeightUnit_Unknown_Fails()
    {
        var entry = Valid();
        entry.WeightUnit = (EWeightUnit)99;

        AssertSingleError(entry, nameof(WeightEntry.WeightUnit));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2000)]
    public void Note_UpToMaxLength_IsValid(int length)
    {
        var entry = Valid();
        entry.Note = new string('a', length);

        Assert.True(Validate(entry).IsValid);
    }

    [Fact]
    public void Note_TooLong_Fails()
    {
        var entry = Valid();
        entry.Note = new string('a', 2001);

        AssertSingleError(entry, nameof(WeightEntry.Note));
    }

    [Fact]
    public void SeveralProblems_AllReported()
    {
        var entry = new WeightEntry
        {
            ReptileId = Guid.Empty,
            Date = D("2026-12-04"),
            WeightInMg = 0,
            WeightUnit = (EWeightUnit)99,
            Note = new string('a', 2001),
        };

        Assert.Equal(5, Validate(entry).Errors.Count);
    }
}
