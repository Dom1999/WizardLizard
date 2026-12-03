namespace LizardWizard.Shared.Validation
{
    //Thrown when invalid data reaches a repository
    public class ValidationException : Exception
    {
        public IReadOnlyList<ValidationError> Errors { get; }

        public ValidationException(ValidationResult Result)
            : base(string.Join(" ", Result.Errors.Select(error => error.Message)))
        {
            Errors = Result.Errors;
        }
    }
}
