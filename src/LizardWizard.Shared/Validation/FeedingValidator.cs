using LizardWizard.Shared.Models;

namespace LizardWizard.Shared.Validation
{
    public static class FeedingValidator
    {
        public static ValidationResult Validate(FeedingRecord Record, DateOnly Today)
        {

            var errors = new List<ValidationError>();

            var entry = Record.FeedingEntry;

            //Deleted lines are ignored by every rule
            var foodLines = Record.FoodLines.Where(line => !line.IsDeleted).ToList();
            var supplementLines = Record.SupplementLines.Where(line => !line.IsDeleted).ToList();

            //Entry Validation
            if (entry.ReptileId == Guid.Empty)
            {
                errors.Add(new ValidationError(nameof(entry.ReptileId), "Reptile is required."));
            }
            if (!Enum.IsDefined(typeof(EFeedingOutcome), entry.FeedingOutcome))
            {
                errors.Add(new ValidationError(nameof(entry.FeedingOutcome), "Feeding outcome is not a known value."));
            }
            if (entry.Date > Today)
            {
                errors.Add(new ValidationError(nameof(entry.Date), "Feeding date must not be in the future."));
            }

            if (entry.Note is not null && entry.Note.Length > ValidationLimits.NOTE_MAX_LENGTH)
            {
                errors.Add(new ValidationError(nameof(entry.Note), $"Note must not be longer than {ValidationLimits.NOTE_MAX_LENGTH} characters."));
            }

            //Outcome Validation
            bool hasLines = foodLines.Count > 0 || supplementLines.Count > 0;

            if (entry.FeedingOutcome == EFeedingOutcome.Fed && !hasLines)
            {
                errors.Add(new ValidationError(nameof(Record.FoodLines), "A feeding must have at least one food or supplement."));
            }
            if (entry.FeedingOutcome == EFeedingOutcome.Refused && hasLines)
            {
                errors.Add(new ValidationError(nameof(Record.FoodLines), "A refused feeding must not have any food or supplements."));
            }

            //Food Line Validation
            for (int i = 0; i < foodLines.Count; i++)
            {
                var line = foodLines[i];

                if (line.FeedingEntryId != entry.Id)
                {
                    errors.Add(new ValidationError(nameof(Record.FoodLines), $"Food line {i + 1}: line belongs to a different feeding."));
                }
                if (line.FoodItemId == Guid.Empty)
                {
                    errors.Add(new ValidationError(nameof(Record.FoodLines), $"Food line {i + 1}: food is required."));
                }
                if (line.Quantity <= 0)
                {
                    errors.Add(new ValidationError(nameof(Record.FoodLines), $"Food line {i + 1}: quantity must be greater than 0."));
                }
            }

            //Supplement Line Validation
            for (int i = 0; i < supplementLines.Count; i++)
            {
                var line = supplementLines[i];

                if (line.FeedingEntryId != entry.Id)
                {
                    errors.Add(new ValidationError(nameof(Record.SupplementLines), $"Supplement line {i + 1}: line belongs to a different feeding."));
                }
                if (line.SupplementId == Guid.Empty)
                {
                    errors.Add(new ValidationError(nameof(Record.SupplementLines), $"Supplement line {i + 1}: supplement is required."));
                }
                if (line.Amount <= 0)
                {
                    errors.Add(new ValidationError(nameof(Record.SupplementLines), $"Supplement line {i + 1}: amount must be greater than 0."));
                }
                if (line.FoodLineId is Guid foodLineId && !foodLines.Any(food => food.Id == foodLineId))
                {
                    errors.Add(new ValidationError(nameof(Record.SupplementLines), $"Supplement line {i + 1}: the food it was on is not in this feeding."));
                }
            }

            //Duplicate Line Validation
            if (foodLines.DistinctBy(line => line.Id).Count() != foodLines.Count)
            {
                errors.Add(new ValidationError(nameof(Record.FoodLines), "Two food lines have the same id."));
            }
            if (supplementLines.DistinctBy(line => line.Id).Count() != supplementLines.Count)
            {
                errors.Add(new ValidationError(nameof(Record.SupplementLines), "Two supplement lines have the same id."));
            }

            return new ValidationResult(errors);
        }
    }
}
