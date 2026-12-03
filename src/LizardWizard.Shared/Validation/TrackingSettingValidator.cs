using LizardWizard.Shared.Models;

namespace LizardWizard.Shared.Validation
{
    public static class TrackingSettingValidator
    {
        //Takes all settings of one reptile, because modules can depend on each other
        public static ValidationResult Validate(IReadOnlyList<TrackingSetting> Settings)
        {

            var errors = new List<ValidationError>();

            var settings = Settings.Where(setting => !setting.IsDeleted).ToList();

            //Reptile Validation
            if (settings.Any(setting => setting.ReptileId == Guid.Empty))
            {
                errors.Add(new ValidationError(nameof(TrackingSetting.ReptileId), "Reptile is required."));
            }
            if (settings.DistinctBy(setting => setting.ReptileId).Count() > 1)
            {
                errors.Add(new ValidationError(nameof(TrackingSetting.ReptileId), "All settings must belong to the same reptile."));
            }

            //Module Validation
            if (settings.Any(setting => !Enum.IsDefined(typeof(ETrackingModule), setting.TrackingModule)))
            {
                errors.Add(new ValidationError(nameof(TrackingSetting.TrackingModule), "Tracking module is not a known value."));
            }
            if (settings.DistinctBy(setting => setting.TrackingModule).Count() != settings.Count)
            {
                errors.Add(new ValidationError(nameof(TrackingSetting.TrackingModule), "A module must not have more than one setting."));
            }

            //Supplements Validation, no row means disabled
            bool feedingEnabled = settings.Any(setting => setting.TrackingModule == ETrackingModule.Feeding && setting.IsEnabled);
            bool supplementsEnabled = settings.Any(setting => setting.TrackingModule == ETrackingModule.Supplements && setting.IsEnabled);

            if (supplementsEnabled && !feedingEnabled)
            {
                errors.Add(new ValidationError(nameof(TrackingSetting.IsEnabled), "Supplements can only be enabled when feeding is enabled."));
            }

            return new ValidationResult(errors);
        }
    }
}
