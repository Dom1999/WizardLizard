using LizardWizard.Shared.Models;
using LizardWizard.Shared.Validation;

namespace LizardWizard.Shared.Tests.Validation;

public class TrackingSettingValidatorTests
{
    private static readonly Guid ReptileId = Guid.NewGuid();

    private static TrackingSetting Setting(ETrackingModule module, bool enabled, Guid? reptileId = null) => new()
    {
        ReptileId = reptileId ?? ReptileId,
        TrackingModule = module,
        IsEnabled = enabled,
    };

    private static ValidationResult Validate(params TrackingSetting[] settings) => TrackingSettingValidator.Validate(settings);

    private static void AssertSingleError(string property, params TrackingSetting[] settings)
    {
        var error = Assert.Single(Validate(settings).Errors);
        Assert.Equal(property, error.Property);
    }

    // --- Valid settings ----------------------------------------------------------

    [Fact]
    public void NoSettings_IsValid()
    {
        Assert.True(Validate().IsValid);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void EveryModule_SameState_IsValid(bool enabled)
    {
        var settings = Enum.GetValues<ETrackingModule>().Select(module => Setting(module, enabled)).ToArray();

        Assert.True(Validate(settings).IsValid);
    }

    [Theory]
    [InlineData(ETrackingModule.Feeding)]
    [InlineData(ETrackingModule.Weight)]
    [InlineData(ETrackingModule.Poop)]
    public void ModuleWithoutDependency_EnabledAlone_IsValid(ETrackingModule module)
    {
        Assert.True(Validate(Setting(module, true)).IsValid);
    }

    // --- Reptile -----------------------------------------------------------------

    [Fact]
    public void ReptileId_Empty_Fails()
    {
        AssertSingleError(nameof(TrackingSetting.ReptileId), Setting(ETrackingModule.Weight, true, Guid.Empty));
    }

    [Fact]
    public void DifferentReptiles_Fails()
    {
        AssertSingleError(nameof(TrackingSetting.ReptileId),
            Setting(ETrackingModule.Weight, true),
            Setting(ETrackingModule.Poop, true, Guid.NewGuid()));
    }

    // --- Module ------------------------------------------------------------------

    [Fact]
    public void Module_Unknown_Fails()
    {
        AssertSingleError(nameof(TrackingSetting.TrackingModule), Setting((ETrackingModule)99, true));
    }

    [Fact]
    public void Module_Twice_Fails()
    {
        AssertSingleError(nameof(TrackingSetting.TrackingModule),
            Setting(ETrackingModule.Weight, true),
            Setting(ETrackingModule.Weight, false));
    }

    // --- Supplements need Feeding ------------------------------------------------

    [Theory]
    [InlineData(true, true, true)]
    [InlineData(true, false, true)]
    [InlineData(false, false, true)]
    [InlineData(false, true, false)]
    public void Supplements_NeedFeeding(bool feeding, bool supplements, bool valid)
    {
        var result = Validate(Setting(ETrackingModule.Feeding, feeding), Setting(ETrackingModule.Supplements, supplements));

        Assert.Equal(valid, result.IsValid);
    }

    [Fact]
    public void Supplements_BeforeFeedingInTheList_IsValid()
    {
        Assert.True(Validate(Setting(ETrackingModule.Supplements, true), Setting(ETrackingModule.Feeding, true)).IsValid);
    }

    [Fact]
    public void Supplements_WithoutFeedingRow_Fails()
    {
        // No row means disabled.
        AssertSingleError(nameof(TrackingSetting.IsEnabled), Setting(ETrackingModule.Supplements, true));
    }

    [Fact]
    public void Supplements_WithAnotherModuleEnabled_StillFails()
    {
        AssertSingleError(nameof(TrackingSetting.IsEnabled),
            Setting(ETrackingModule.Supplements, true),
            Setting(ETrackingModule.Weight, true));
    }

    // --- Deleted settings --------------------------------------------------------

    [Fact]
    public void DeletedFeeding_DoesNotCountAsEnabled()
    {
        var feeding = Setting(ETrackingModule.Feeding, true);
        feeding.IsDeleted = true;

        AssertSingleError(nameof(TrackingSetting.IsEnabled), feeding, Setting(ETrackingModule.Supplements, true));
    }

    [Fact]
    public void DeletedSettings_AreNotChecked()
    {
        var duplicate = Setting(ETrackingModule.Weight, true);
        var otherReptile = Setting(ETrackingModule.Poop, true, Guid.NewGuid());
        var unknownModule = Setting((ETrackingModule)99, true);
        duplicate.IsDeleted = true;
        otherReptile.IsDeleted = true;
        unknownModule.IsDeleted = true;

        Assert.True(Validate(Setting(ETrackingModule.Weight, true), duplicate, otherReptile, unknownModule).IsValid);
    }

    // --- Several errors at once --------------------------------------------------

    [Fact]
    public void SeveralProblems_AllReported()
    {
        var result = Validate(
            Setting(ETrackingModule.Supplements, true),
            Setting((ETrackingModule)99, true),
            Setting((ETrackingModule)99, true, Guid.NewGuid()));

        // Two reptiles, unknown module, duplicate module, supplements without feeding.
        Assert.Equal(4, result.Errors.Count);
    }
}
