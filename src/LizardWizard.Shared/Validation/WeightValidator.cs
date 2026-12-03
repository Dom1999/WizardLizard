using LizardWizard.Shared.Models;

namespace LizardWizard.Shared.Validation
{
    public static class WeightValidator
    {
        public static ValidationResult Validate(WeightEntry Entry, DateOnly Today)
        {

            var errors = new List<ValidationError>();

            if (Entry.ReptileId == Guid.Empty)
            {
                errors.Add(new ValidationError(nameof(Entry.ReptileId), "Reptile is required."));
            }
            if (Entry.Date > Today)
            {
                errors.Add(new ValidationError(nameof(Entry.Date), "Weight date must not be in the future."));
            }
            if (Entry.WeightInMg <= 0)
            {
                errors.Add(new ValidationError(nameof(Entry.WeightInMg), "Weight must be greater than 0."));
            }
            else if (Entry.WeightInMg > ValidationLimits.WEIGHT_MAX_MG)
            {
                errors.Add(new ValidationError(nameof(Entry.WeightInMg), "Weight must not be more than 2000 kg."));
            }
            if (!Enum.IsDefined(typeof(EWeightUnit), Entry.WeightUnit))
            {
                errors.Add(new ValidationError(nameof(Entry.WeightUnit), "Weight unit is not a known value."));
            }
            if (Entry.Note is not null && Entry.Note.Length > ValidationLimits.NOTE_MAX_LENGTH)
            {
                errors.Add(new ValidationError(nameof(Entry.Note), $"Note must not be longer than {ValidationLimits.NOTE_MAX_LENGTH} characters."));
            }

            return new ValidationResult(errors);
        }
    }
}
