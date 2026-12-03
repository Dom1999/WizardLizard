using LizardWizard.Shared.Models;

namespace LizardWizard.Shared.Validation
{
    public static class PoopValidator
    {
        public static ValidationResult Validate(PoopEntry Entry, DateOnly Today)
        {

            var errors = new List<ValidationError>();

            if (Entry.ReptileId == Guid.Empty)
            {
                errors.Add(new ValidationError(nameof(Entry.ReptileId), "Reptile is required."));
            }
            if (Entry.Date > Today)
            {
                errors.Add(new ValidationError(nameof(Entry.Date), "Poop date must not be in the future."));
            }
            if (Entry.ImageFileName is not null &&
                (Entry.ImageFileName.Length == 0 || Path.GetFileName(Entry.ImageFileName) != Entry.ImageFileName))
            {
                errors.Add(new ValidationError(nameof(Entry.ImageFileName), "Image must be a file name, not a path."));
            }

            if (Entry.Note is not null && Entry.Note.Length > ValidationLimits.NOTE_MAX_LENGTH)
            {
                errors.Add(new ValidationError(nameof(Entry.Note), $"Note must not be longer than {ValidationLimits.NOTE_MAX_LENGTH} characters."));
            }

            return new ValidationResult(errors);
        }
    }
}
