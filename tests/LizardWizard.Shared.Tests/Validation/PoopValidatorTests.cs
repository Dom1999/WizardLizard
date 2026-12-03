using System.Globalization;
using LizardWizard.Shared.Models;
using LizardWizard.Shared.Validation;

namespace LizardWizard.Shared.Tests.Validation;

public class PoopValidatorTests
{
    private static readonly DateOnly Today = new(2026, 12, 3);

    private static DateOnly D(string value) => DateOnly.ParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static PoopEntry Valid() => new()
    {
        ReptileId = Guid.NewGuid(),
        Date = Today,
    };

    private static ValidationResult Validate(PoopEntry entry) => PoopValidator.Validate(entry, Today);

    private static void AssertSingleError(PoopEntry entry, string property)
    {
        var error = Assert.Single(Validate(entry).Errors);
        Assert.Equal(property, error.Property);
    }

    [Fact]
    public void RequiredFieldsOnly_IsValid()
    {
        Assert.True(Validate(Valid()).IsValid);
    }

    [Fact]
    public void ReptileId_Empty_Fails()
    {
        var entry = new PoopEntry { ReptileId = Guid.Empty, Date = Today };

        AssertSingleError(entry, nameof(PoopEntry.ReptileId));
    }

    [Fact]
    public void Date_Past_IsValid()
    {
        var entry = Valid();
        entry.Date = D("2020-01-01");

        Assert.True(Validate(entry).IsValid);
    }

    [Fact]
    public void Date_Tomorrow_Fails()
    {
        var entry = Valid();
        entry.Date = D("2026-12-04");

        AssertSingleError(entry, nameof(PoopEntry.Date));
    }

    [Fact]
    public void ImageFileName_BareFileName_IsValid()
    {
        var entry = Valid();
        entry.ImageFileName = "3f2a9c1e-photo.png";

        Assert.True(Validate(entry).IsValid);
    }

    [Theory]
    [InlineData("")]
    [InlineData("images/poop.jpg")]
    [InlineData("../poop.jpg")]
    [InlineData("images/")]
    public void ImageFileName_EmptyOrPath_Fails(string fileName)
    {
        var entry = Valid();
        entry.ImageFileName = fileName;

        AssertSingleError(entry, nameof(PoopEntry.ImageFileName));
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

        AssertSingleError(entry, nameof(PoopEntry.Note));
    }

    [Fact]
    public void SeveralProblems_AllReported()
    {
        var entry = new PoopEntry
        {
            ReptileId = Guid.Empty,
            Date = D("2026-12-04"),
            ImageFileName = "",
            Note = new string('a', 2001),
        };

        Assert.Equal(4, Validate(entry).Errors.Count);
    }
}
