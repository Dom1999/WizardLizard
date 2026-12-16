using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LizardWizard.Shared.Services;
using System.Globalization;

namespace LizardWizard.App.ViewModels
{
    public partial class CalendarViewModel : ObservableObject
    {
        [ObservableProperty]
        public partial string Title { get; private set; } = "";

        [ObservableProperty]
        public partial IReadOnlyList<CalendarDayItem> Days { get; set; } = [];

        public IReadOnlyList<string> WeekdayNames { get; }

        public HeaderViewModel Header { get; }

        private CalendarMonth _month;

        private static DateOnly Today => DateOnly.FromDateTime(DateTime.Now);

        public CalendarViewModel(HeaderViewModel Header)
        {
            this.Header = Header;
            _month = new CalendarMonth(Today.Year, Today.Month, Today);
            ShowMonth(_month);

            var names = CultureInfo.CurrentCulture.DateTimeFormat;
            WeekdayNames = _month.WeekdayOrder.Select(day => names.GetAbbreviatedDayName(day)).ToList();
        }

        private void ShowMonth(CalendarMonth Month)
        {
            _month = Month;
            DateOnly date = new DateOnly(Month.Year, Month.Month, 1);

            this.Title = date.ToString("MMMM yyyy"); ;

            Days = _month.Weeks.SelectMany(week => week).Select((day, index) =>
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
