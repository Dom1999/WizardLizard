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

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
        public CalendarViewModel(HeaderViewModel Header)
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
        {
            this.Header = Header;
            var month = new CalendarMonth(Today.Year, Today.Month, Today);
            ShowMonth(month);

            var names = CultureInfo.CurrentCulture.DateTimeFormat;
            WeekdayNames = month.WeekdayOrder.Select(day => names.GetAbbreviatedDayName(day)).ToList();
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
