using System.Globalization;
using LizardWizard.Shared.Models;
using LizardWizard.Shared.Services;

namespace LizardWizard.Shared.Tests.Services;

public class WeightConverterTests
{
    // decimal can't be used in attributes, so amounts are passed as strings.
    private static decimal D(string value) => decimal.Parse(value, CultureInfo.InvariantCulture);

    [Theory]
    [InlineData("1", EWeightUnit.Milligram, 1)]
    [InlineData("1", EWeightUnit.Gram, 1_000)]
    [InlineData("1", EWeightUnit.Kilogram, 1_000_000)]
    [InlineData("1", EWeightUnit.Ounce, 28_349)]      // 28349.523125
    [InlineData("1", EWeightUnit.Pound, 453_592)]     // 453592.37
    [InlineData("45.5", EWeightUnit.Gram, 45_500)]
    [InlineData("0.35", EWeightUnit.Kilogram, 350_000)]
    [InlineData("1.5", EWeightUnit.Ounce, 42_524)]    // 42524.2846875
    public void ToMilligrams_ConvertsEachUnit(string amount, EWeightUnit unit, int expectedMg)
    {
        Assert.Equal(expectedMg, WeightConverter.ToMiligrams(D(amount), unit));
    }

    [Theory]
    [InlineData(EWeightUnit.Milligram)]
    [InlineData(EWeightUnit.Gram)]
    [InlineData(EWeightUnit.Kilogram)]
    [InlineData(EWeightUnit.Ounce)]
    [InlineData(EWeightUnit.Pound)]
    public void ToMilligrams_Zero_IsZero(EWeightUnit unit)
    {
        Assert.Equal(0, WeightConverter.ToMiligrams(0M, unit));
    }

    [Theory]
    [InlineData("0.0004", 0)]  // 0.4 mg
    [InlineData("0.0005", 0)]  // 0.5 mg
    [InlineData("0.0025", 2)]  // 2.5 mg
    [InlineData("0.0029", 2)]  // 2.9 mg
    public void ToMilligrams_TruncatesFractionalMg(string grams, int expectedMg)
    {
        Assert.Equal(expectedMg, WeightConverter.ToMiligrams(D(grams), EWeightUnit.Gram));
    }

    [Theory]
    [InlineData(1_234, EWeightUnit.Milligram, "1234")]
    [InlineData(45_500, EWeightUnit.Gram, "45.5")]
    [InlineData(1_000_000, EWeightUnit.Kilogram, "1")]
    [InlineData(350_000, EWeightUnit.Kilogram, "0.35")]
    [InlineData(28_350, EWeightUnit.Ounce, "1")]
    [InlineData(453_592, EWeightUnit.Pound, "1")]
    [InlineData(45_678, EWeightUnit.Gram, "45.68")]   // display rounds to 2 decimals
    [InlineData(0, EWeightUnit.Ounce, "0")]
    public void FromMilligrams_ConvertsEachUnit(int mg, EWeightUnit unit, string expected)
    {
        Assert.Equal(D(expected), WeightConverter.FromMiligrams(mg, unit));
    }

    [Theory]
    [InlineData("1.5", EWeightUnit.Ounce)]
    [InlineData("2.25", EWeightUnit.Pound)]
    [InlineData("123.45", EWeightUnit.Gram)]
    [InlineData("0.07", EWeightUnit.Kilogram)]
    [InlineData("850", EWeightUnit.Milligram)]
    public void RoundTrip_ReturnsTheEnteredValue(string amount, EWeightUnit unit)
    {
        var mg = WeightConverter.ToMiligrams(D(amount), unit);

        Assert.Equal(D(amount), WeightConverter.FromMiligrams(mg, unit));
    }

    [Fact]
    public void ToMilligrams_UnknownUnit_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => WeightConverter.ToMiligrams(1M, (EWeightUnit)99));
    }

    [Fact]
    public void FromMilligrams_UnknownUnit_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => WeightConverter.FromMiligrams(1, (EWeightUnit)99));
    }
}
