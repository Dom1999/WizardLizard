using LizardWizard.Shared.Models;

namespace LizardWizard.Shared.Validation
{
    public static class ReptileValidator
    {
        private const int NAME_MAX_LENGTH = 30;
        private const int MORPH_MAX_LENGTH = 30;

        public static ValidationResult Validate(ReptileProfile Reptile, DateOnly Today)
        {

            var errors = new List<ValidationError>();

            //Required Fields Validation

            //Name Validation
            if (string.IsNullOrWhiteSpace(Reptile.Name))
            {
                errors.Add(new ValidationError(nameof(Reptile.Name), "Name is required."));
            }
            else if (Reptile.Name.Length > NAME_MAX_LENGTH)
            {
                errors.Add(new ValidationError(nameof(Reptile.Name), $"Name must not be longer than {NAME_MAX_LENGTH} characters."));
            }

            //Validate Enum Values
            if (!Enum.IsDefined(typeof(ESpecies), Reptile.Species))
            {
                errors.Add(new ValidationError(nameof(Reptile.Species), "Species is not a known value."));
            }
            if (!Enum.IsDefined(typeof(EStatus), Reptile.Status))
            {
                errors.Add(new ValidationError(nameof(Reptile.Status), "Status is not a known value."));
            }
            if (!Enum.IsDefined(typeof(ESex), Reptile.Sex))
            {
                errors.Add(new ValidationError(nameof(Reptile.Sex), "Sex is not a known value."));
            }
            if (Reptile.BirthDatePrecision is EBirthDatePrecision precision && !Enum.IsDefined(typeof(EBirthDatePrecision), precision))
            {
                errors.Add(new ValidationError(nameof(Reptile.BirthDatePrecision), "Birth date precision is not a known value."));
            }
            if (Reptile.LifeStage is ELifeStage lifeStage && !Enum.IsDefined(typeof(ELifeStage), lifeStage))
            {
                errors.Add(new ValidationError(nameof(Reptile.LifeStage), "Life stage is not a known value."));
            }

            //Birth Date Validation
            if (Reptile.BirthDate is null != Reptile.BirthDatePrecision is null)
            {
                errors.Add(new ValidationError(nameof(Reptile.BirthDate), "Birth date and birth date precision must both be set, or neither."));
            }

            //Life Stage Validation
            if (Reptile.LifeStage is null != Reptile.LifeStageSetOn is null)
            {
                errors.Add(new ValidationError(nameof(Reptile.LifeStage), "Life stage and the date it was set must both be set, or neither."));
            }
            if (Reptile.BirthDate is not null && Reptile.LifeStage is not null)
            {
                errors.Add(new ValidationError(nameof(Reptile.LifeStage), "Set either a birth date or a life stage, not both."));
            }

            //Future Date Validation
            if (Reptile.BirthDate > Today)
            {
                errors.Add(new ValidationError(nameof(Reptile.BirthDate), "Birth date must not be in the future."));
            }
            if (Reptile.LifeStageSetOn > Today)
            {
                errors.Add(new ValidationError(nameof(Reptile.LifeStageSetOn), "Life stage date must not be in the future."));
            }
            if (Reptile.AcquiredDate > Today)
            {
                errors.Add(new ValidationError(nameof(Reptile.AcquiredDate), "Acquired date must not be in the future."));
            }
            if (Reptile.StatusChangedOn > Today)
            {
                errors.Add(new ValidationError(nameof(Reptile.StatusChangedOn), "Status date must not be in the future."));
            }

            //Date Order Validation
            if (Reptile.AcquiredDate < Reptile.BirthDate)
            {
                errors.Add(new ValidationError(nameof(Reptile.AcquiredDate), "Acquired date must not be before the birth date."));
            }
            if (Reptile.StatusChangedOn < Reptile.BirthDate)
            {
                errors.Add(new ValidationError(nameof(Reptile.StatusChangedOn), "Status date must not be before the birth date."));
            }
            if (Reptile.StatusChangedOn < Reptile.AcquiredDate)
            {
                errors.Add(new ValidationError(nameof(Reptile.StatusChangedOn), "Status date must not be before the acquired date."));
            }

            //Status Validation
            if (Reptile.Status != EStatus.Alive && Reptile.StatusChangedOn is null)
            {
                errors.Add(new ValidationError(nameof(Reptile.StatusChangedOn), "Status date is required when the reptile is not alive."));
            }

            //Optional Text Validation
            if (Reptile.Morph is not null && Reptile.Morph.Length > MORPH_MAX_LENGTH)
            {
                errors.Add(new ValidationError(nameof(Reptile.Morph), $"Morph must not be longer than {MORPH_MAX_LENGTH} characters."));
            }
            if (Reptile.ImageFileName is not null &&
                (Reptile.ImageFileName.Length == 0 || Path.GetFileName(Reptile.ImageFileName) != Reptile.ImageFileName))
            {
                errors.Add(new ValidationError(nameof(Reptile.ImageFileName), "Image must be a file name, not a path."));
            }

            return new ValidationResult(errors);
        }
    }
}
