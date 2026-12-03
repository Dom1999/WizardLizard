using LizardWizard.Shared.Models;

namespace LizardWizard.Shared.Validation
{
    public static class ReptileNoteValidator
    {
        private const int TITLE_MAX_LENGTH = 50;

        public static ValidationResult Validate(ReptileNote Note)
        {

            var errors = new List<ValidationError>();

            if (Note.ReptileId == Guid.Empty)
            {
                errors.Add(new ValidationError(nameof(Note.ReptileId), "Reptile is required."));
            }
            if (Note.Title is not null && Note.Title.Length > TITLE_MAX_LENGTH)
            {
                errors.Add(new ValidationError(nameof(Note.Title), $"Title must not be longer than {TITLE_MAX_LENGTH} characters."));
            }
            if (string.IsNullOrWhiteSpace(Note.Body))
            {
                errors.Add(new ValidationError(nameof(Note.Body), "Note text is required."));
            }
            else if (Note.Body.Length > ValidationLimits.NOTE_MAX_LENGTH)
            {
                errors.Add(new ValidationError(nameof(Note.Body), $"Note text must not be longer than {ValidationLimits.NOTE_MAX_LENGTH} characters."));
            }

            return new ValidationResult(errors);
        }
    }
}
