namespace LizardWizard.Shared.Validation
{
    public class ValidationResult
    {
        public IReadOnlyList<ValidationError> Errors { get; init; }
        public bool IsValid => Errors.Count == 0;

        public ValidationResult(List<ValidationError> errors)
        {
            Errors = errors;
        }
    }

    public record ValidationError
    {
        public string? Property;
        public string Message;

        public ValidationError(string? Property, string Message)
        {
            this.Property = Property;
            this.Message = Message;
        }
    }
}
