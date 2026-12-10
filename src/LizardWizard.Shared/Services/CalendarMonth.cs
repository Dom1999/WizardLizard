namespace LizardWizard.Shared.Services
{
    public sealed class CalendarMonth
    {
        public const int WEEKS_IN_GRID = 6;

        public const int DAYS_IN_WEEK = 7;

        /// <summary>Every grid row starts on this weekday (see docs/data-model.md, section 1).</summary>
        public const DayOfWeek WEEK_START = DayOfWeek.Monday;

        public int Year { get; }

        public int Month { get; }

        public IReadOnlyList<IReadOnlyList<CalendarDay>> Weeks {  get; }

        public DateOnly FirstVisibleDate => Weeks[0][0].Date;
        public DateOnly LastVisibleDate => Weeks[^1][^1].Date;

        public IReadOnlyList<DayOfWeek> WeekdayOrder { get; } = [
            DayOfWeek.Monday,
            DayOfWeek.Tuesday,
            DayOfWeek.Wednesday,
            DayOfWeek.Thursday,
            DayOfWeek.Friday,
            DayOfWeek.Saturday,
            DayOfWeek.Sunday,

        ];


        public CalendarMonth(int Year, int Month, DateOnly Today)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(Month, 1);
            ArgumentOutOfRangeException.ThrowIfGreaterThan(Month, 12);

            this.Year = Year;
            this.Month = Month;

            var firstOfMonth = new DateOnly(Year, Month, 1);

            Weeks = FillCalendarWeeks(firstOfMonth, Today);
        }

        public CalendarMonth Previous(DateOnly Today)
        {
            var firstOfPrevious = new DateOnly(Year, Month, 1).AddMonths(-1);
            return new CalendarMonth(firstOfPrevious.Year, firstOfPrevious.Month, Today);
        }

        public CalendarMonth Next(DateOnly Today)
        {
            var firstOfNext = new DateOnly(Year, Month, 1).AddMonths(1);
            return new CalendarMonth(firstOfNext.Year, firstOfNext.Month, Today);
        }

        private IReadOnlyList<IReadOnlyList<CalendarDay>> FillCalendarWeeks(DateOnly FirstOfTheMonth, DateOnly Today)
        {
            int stepBack = ((int)FirstOfTheMonth.DayOfWeek - (int)WEEK_START + DAYS_IN_WEEK) % DAYS_IN_WEEK;
            var gridStart = FirstOfTheMonth.AddDays(-stepBack);
            var weeks = new List<IReadOnlyList<CalendarDay>>(WEEKS_IN_GRID);

            for (int week = 0; week < WEEKS_IN_GRID; week++)
            {
                var days = new List<CalendarDay>(DAYS_IN_WEEK);

                for (int day = 0; day < DAYS_IN_WEEK; day++)
                {
                    var date = gridStart.AddDays(week * DAYS_IN_WEEK + day);

                    days.Add(new CalendarDay
                    {
                        Date = date,
                        IsInDisplayedMonth = date.Year == Year && date.Month == Month,
                        IsToday = date == Today,
                    });
                }

                weeks.Add(days);
            }

            return weeks;
        }
    }
}
