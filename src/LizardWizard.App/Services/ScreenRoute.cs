namespace LizardWizard.App.Services
{
    public static class ScreenRoute
    {
        public const string Entry = "Entry";
        public const string Calendar = "Calendar";


        public static string GetAddress(EScreen Screen)
        {
            string ScreenAddress = "";
            switch (Screen)
            {
                case EScreen.EntryScreen:
                    ScreenAddress = Entry;
                    break;
                case EScreen.CalendarScreen:
                    ScreenAddress = Calendar;
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(Screen));
            }

            return "//" + ScreenAddress;
        }
    }
}
