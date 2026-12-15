using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LizardWizard.Shared.Services;
using System.Globalization;

namespace LizardWizard.App.ViewModels
{
    public partial class CalendarViewModel : ObservableObject
    {
        private CalendarMonth _month;

        private static DateOnly Today => DateOnly.FromDateTime(DateTime.Now);

        [ObservableProperty]
        public partial string Title { get; private set; } = "";

        [ObservableProperty]
        public partial IReadOnlyList<CalendarDayItem> Days { get; set; } = [];

        public IReadOnlyList<string> WeekdayNames { get; }

        public CalendarViewModel()
        {
            var month = new CalendarMonth(Today.Year, Today.Month, Today);
            ShowMonth(month);
            

            var names = CultureInfo.CurrentCulture.DateTimeFormat;
            WeekdayNames = month.WeekdayOrder.Select(day => names.GetAbbreviatedDayName(day)).ToList();
        }

        private void ShowMonth(CalendarMonth Month)
        {
            _month = Month;
            DateOnly date = new DateOnly(Month.Year, Month.Month, 1);

            string s = date.ToString("MMMM yyyy");

            this.Title = s;

            Days = Month.Weeks.SelectMany(week => week).Select((day, index) =>
            new CalendarDayItem(day, index / CalendarMonth.DAYS_IN_WEEK, index % CalendarMonth.DAYS_IN_WEEK))
                .ToList();
        }

        [RelayCommand]
        private void PreviousMonth() { ShowMonth(_month.Previous(Today)); }

        [RelayCommand]
        private void NextMonth() { ShowMonth(_month.Next(Today)); }

        [RelayCommand]
        private void SelectDay(CalendarDayItem Item) { }
    }
}
