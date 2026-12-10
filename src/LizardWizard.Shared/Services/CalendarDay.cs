namespace LizardWizard.Shared.Services
{
    public sealed record class CalendarDay
    {
        public DateOnly Date {  get; init; }

        public bool IsInDisplayedMonth { get; init; }

        public bool IsToday{  get; init; }
    }
}
