using System.Globalization;
using LizardWizard.Shared.Models;
using LizardWizard.Shared.Validation;

namespace LizardWizard.Shared.Tests.Validation;

public class ReptileValidatorTests
{
    private static readonly DateOnly Today = new(2026, 12, 3);

    private static DateOnly D(string value) => DateOnly.ParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture);

    // A valid reptile with only the required fields. Each test breaks one thing.
    private static ReptileProfile Valid() => new()
    {
        Name = "Spike",
        Species = ESpecies.LeopardGecko,
        Status = EStatus.Alive,
    };

    private static ValidationResult Validate(ReptileProfile reptile) => ReptileValidator.Validate(reptile, Today);

    // Fails with exactly one error, on the given property.
    private static void AssertSingleError(ReptileProfile reptile, string property)
    {
        var error = Assert.Single(Validate(reptile).Errors);
        Assert.Equal(property, error.Property);
    }

    // --- Valid profiles ----------------------------------------------------------

    [Fact]
    public void RequiredFieldsOnly_IsValid()
    {
        Assert.True(Validate(Valid()).IsValid);
    }

    [Fact]
    public void FullProfile_WithBirthDate_IsValid()
    {
        var reptile = Valid();
        reptile.Sex = ESex.Female;
        reptile.BirthDate = D("2024-05-20");
        reptile.BirthDatePrecision = EBirthDatePrecision.Exact;
        reptile.AcquiredDate = D("2024-08-01");
        reptile.Morph = "Mack Snow";
        reptile.ImageFileName = "spike.jpg";

        Assert.True(Validate(reptile).IsValid);
    }

    [Fact]
    public void ManualLifeStage_IsValid()
    {
        var reptile = Valid();
        reptile.LifeStage = ELifeStage.Juvenile;
        reptile.LifeStageSetOn = D("2026-10-01");

        Assert.True(Validate(reptile).IsValid);
    }

    [Theory]
    [InlineData(EStatus.Deceased)]
    [InlineData(EStatus.Rehomed)]
    public void NotAlive_WithStatusDate_IsValid(EStatus status)
    {
        var reptile = Valid();
        reptile.Status = status;
        reptile.StatusChangedOn = D("2026-11-01");

        Assert.True(Validate(reptile).IsValid);
    }

    [Fact]
    public void Alive_WithOldStatusDate_IsValid()
    {
        // A rehomed reptile that came back keeps its status history.
        var reptile = Valid();
        reptile.StatusChangedOn = D("2026-11-01");

        Assert.True(Validate(reptile).IsValid);
    }

    // --- Name --------------------------------------------------------------------

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Name_Empty_Fails(string? name)
    {
        var reptile = Valid();
        reptile.Name = name!;

        AssertSingleError(reptile, nameof(ReptileProfile.Name));
    }

    [Theory]
    [InlineData(30, true)]
    [InlineData(31, false)]
    public void Name_MaxLength(int length, bool valid)
    {
        var reptile = Valid();
        reptile.Name = new string('a', length);

        Assert.Equal(valid, Validate(reptile).IsValid);
    }

    // --- Enums -------------------------------------------------------------------

    [Fact]
    public void Species_Unknown_Fails()
    {
        var reptile = Valid();
        reptile.Species = (ESpecies)99;

        AssertSingleError(reptile, nameof(ReptileProfile.Species));
    }

    [Fact]
    public void Status_Unknown_Fails()
    {
        var reptile = Valid();
        reptile.Status = (EStatus)99;
        reptile.StatusChangedOn = D("2026-11-01");   // not Alive, so a status date is needed too

        AssertSingleError(reptile, nameof(ReptileProfile.Status));
    }

    [Fact]
    public void Sex_Unknown_Fails()
    {
        var reptile = Valid();
        reptile.Sex = (ESex)99;

        AssertSingleError(reptile, nameof(ReptileProfile.Sex));
    }

    [Fact]
    public void BirthDatePrecision_Unknown_Fails()
    {
        var reptile = Valid();
        reptile.BirthDate = D("2024-05-20");
        reptile.BirthDatePrecision = (EBirthDatePrecision)99;

        AssertSingleError(reptile, nameof(ReptileProfile.BirthDatePrecision));
    }

    [Fact]
    public void LifeStage_Unknown_Fails()
    {
        var reptile = Valid();
        reptile.LifeStage = (ELifeStage)99;
        reptile.LifeStageSetOn = D("2026-10-01");

        AssertSingleError(reptile, nameof(ReptileProfile.LifeStage));
    }

    // --- Pairs and either-or -----------------------------------------------------

    [Fact]
    public void BirthDate_WithoutPrecision_Fails()
    {
        var reptile = Valid();
        reptile.BirthDate = D("2024-05-20");

        AssertSingleError(reptile, nameof(ReptileProfile.BirthDate));
    }

    [Fact]
    public void Precision_WithoutBirthDate_Fails()
    {
        var reptile = Valid();
        reptile.BirthDatePrecision = EBirthDatePrecision.Exact;

        AssertSingleError(reptile, nameof(ReptileProfile.BirthDate));
    }

    [Fact]
    public void LifeStage_WithoutSetOn_Fails()
    {
        var reptile = Valid();
        reptile.LifeStage = ELifeStage.Baby;

        AssertSingleError(reptile, nameof(ReptileProfile.LifeStage));
    }

    [Fact]
    public void SetOn_WithoutLifeStage_Fails()
    {
        var reptile = Valid();
        reptile.LifeStageSetOn = D("2026-10-01");

        AssertSingleError(reptile, nameof(ReptileProfile.LifeStage));
    }

    [Fact]
    public void BirthDate_AndLifeStage_Fails()
    {
        var reptile = Valid();
        reptile.BirthDate = D("2024-05-20");
        reptile.BirthDatePrecision = EBirthDatePrecision.Exact;
        reptile.LifeStage = ELifeStage.Adult;
        reptile.LifeStageSetOn = D("2026-10-01");

        AssertSingleError(reptile, nameof(ReptileProfile.LifeStage));
    }

    // --- Future dates (today is allowed, tomorrow is not) ------------------------

    [Theory]
    [InlineData("2026-12-03", true)]
    [InlineData("2026-12-04", false)]
    public void BirthDate_NotInFuture(string date, bool valid)
    {
        var reptile = Valid();
        reptile.BirthDate = D(date);
        reptile.BirthDatePrecision = EBirthDatePrecision.Exact;

        Assert.Equal(valid, Validate(reptile).IsValid);
    }

    [Theory]
    [InlineData("2026-12-03", true)]
    [InlineData("2026-12-04", false)]
    public void LifeStageSetOn_NotInFuture(string date, bool valid)
    {
        var reptile = Valid();
        reptile.LifeStage = ELifeStage.Baby;
        reptile.LifeStageSetOn = D(date);

        Assert.Equal(valid, Validate(reptile).IsValid);
    }

    [Theory]
    [InlineData("2026-12-03", true)]
    [InlineData("2026-12-04", false)]
    public void AcquiredDate_NotInFuture(string date, bool valid)
    {
        var reptile = Valid();
        reptile.AcquiredDate = D(date);

        Assert.Equal(valid, Validate(reptile).IsValid);
    }

    [Theory]
    [InlineData("2026-12-03", true)]
    [InlineData("2026-12-04", false)]
    public void StatusChangedOn_NotInFuture(string date, bool valid)
    {
        var reptile = Valid();
        reptile.Status = EStatus.Deceased;
        reptile.StatusChangedOn = D(date);

        Assert.Equal(valid, Validate(reptile).IsValid);
    }

    // --- Date order (same day is allowed) ----------------------------------------

    [Theory]
    [InlineData("2024-05-20", true)]
    [InlineData("2024-05-19", false)]
    public void AcquiredDate_NotBeforeBirth(string acquired, bool valid)
    {
        var reptile = Valid();
        reptile.BirthDate = D("2024-05-20");
        reptile.BirthDatePrecision = EBirthDatePrecision.Exact;
        reptile.AcquiredDate = D(acquired);

        Assert.Equal(valid, Validate(reptile).IsValid);
    }

    [Theory]
    [InlineData("2024-05-20", true)]
    [InlineData("2024-05-19", false)]
    public void StatusChangedOn_NotBeforeBirth(string changed, bool valid)
    {
        var reptile = Valid();
        reptile.BirthDate = D("2024-05-20");
        reptile.BirthDatePrecision = EBirthDatePrecision.Exact;
        reptile.Status = EStatus.Deceased;
        reptile.StatusChangedOn = D(changed);

        Assert.Equal(valid, Validate(reptile).IsValid);
    }

    [Theory]
    [InlineData("2025-03-01", true)]
    [InlineData("2025-02-28", false)]
    public void StatusChangedOn_NotBeforeAcquired(string changed, bool valid)
    {
        var reptile = Valid();
        reptile.AcquiredDate = D("2025-03-01");
        reptile.Status = EStatus.Rehomed;
        reptile.StatusChangedOn = D(changed);

        Assert.Equal(valid, Validate(reptile).IsValid);
    }

    // --- Status ------------------------------------------------------------------

    [Theory]
    [InlineData(EStatus.Deceased)]
    [InlineData(EStatus.Rehomed)]
    public void NotAlive_WithoutStatusDate_Fails(EStatus status)
    {
        var reptile = Valid();
        reptile.Status = status;

        AssertSingleError(reptile, nameof(ReptileProfile.StatusChangedOn));
    }

    // --- Optional text -----------------------------------------------------------

    [Theory]
    [InlineData(30, true)]
    [InlineData(31, false)]
    public void Morph_MaxLength(int length, bool valid)
    {
        var reptile = Valid();
        reptile.Morph = new string('a', length);

        Assert.Equal(valid, Validate(reptile).IsValid);
    }

    [Theory]
    [InlineData("spike.jpg", true)]
    [InlineData("3f2a9c1e-photo.png", true)]
    [InlineData("", false)]
    [InlineData("images/spike.jpg", false)]
    [InlineData(@"C:\photos\spike.jpg", false)]
    public void ImageFileName_IsBareFileName(string fileName, bool valid)
    {
        var reptile = Valid();
        reptile.ImageFileName = fileName;

        Assert.Equal(valid, Validate(reptile).IsValid);
    }

    // --- Several errors at once --------------------------------------------------

    [Fact]
    public void SeveralProblems_AllReported()
    {
        var reptile = Valid();
        reptile.Name = "";
        reptile.BirthDate = D("2027-01-01");             // future, and no precision
        reptile.Status = EStatus.Deceased;               // no status date

        var properties = Validate(reptile).Errors.Select(e => e.Property).ToList();

        Assert.Contains(nameof(ReptileProfile.Name), properties);
        Assert.Contains(nameof(ReptileProfile.BirthDate), properties);
        Assert.Contains(nameof(ReptileProfile.StatusChangedOn), properties);
        Assert.Equal(4, properties.Count);               // BirthDate is reported twice
    }
}
