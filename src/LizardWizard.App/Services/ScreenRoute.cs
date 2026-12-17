namespace LizardWizard.App.Services
{
    public static class ScreenRoute
    {
        public const string Entry = "Entry";
        public const string Calendar = "Calendar";
        public const string CreateReptileScreen = "CreateReptileScreen";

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
                case EScreen.CreateReptileScreen:
                    ScreenAddress = CreateReptileScreen;
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(Screen));
            }

            return "//" + ScreenAddress;
        }
    }
}
