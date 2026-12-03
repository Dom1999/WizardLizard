namespace LizardWizard.Shared.Validation
{
    //Limits used in more than one place
    public static class ValidationLimits
    {
        //2000 kg, kept below int.MaxValue (about 2147 kg)
        public const int WEIGHT_MAX_MG = 2_000_000_000;

        public const int NOTE_MAX_LENGTH = 2000;
    }
}
