using System.Globalization;
using LizardWizard.Shared.Services;

namespace LizardWizard.Shared.Tests.Services;

public class CalendarMonthTests
{
    // DateOnly can't be used in attributes, so dates are passed as "yyyy-MM-dd" strings.
    private static DateOnly D(string value) => DateOnly.ParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static readonly DateOnly SomeToday = new(2026, 12, 5);

    private static List<CalendarDay> AllDays(CalendarMonth grid) => grid.Weeks.SelectMany(w => w).ToList();

    // --- Grid start (weeks always start on Monday) -------------------------------

    [Theory]
    [InlineData(2026, 12, "2026-11-30")]   // 1 Dec 2026 is a Tuesday: step back 1
    [InlineData(2026, 6, "2026-06-01")]    // 1 Jun 2026 is a Monday: no step back
    [InlineData(2026, 2, "2026-01-26")]    // 1 Feb 2026 is a Sunday: step back 6
    [InlineData(2026, 3, "2026-02-23")]    // 1 Mar 2026 is a Sunday, after a short February
    [InlineData(2027, 1, "2026-12-28")]    // across a year boundary
    public void FirstCell_IsTheMondayOnOrBeforeTheFirst(int year, int month, string expected)
    {
        var grid = new CalendarMonth(year, month, SomeToday);

        Assert.Equal(D(expected), grid.Weeks[0][0].Date);
        Assert.Equal(DayOfWeek.Monday, grid.Weeks[0][0].Date.DayOfWeek);
    }

    // --- Grid shape --------------------------------------------------------------

    [Theory]
    [InlineData(2026, 12)]
    [InlineData(2026, 2)]
    [InlineData(2024, 2)]
    public void Grid_IsSixWeeksOfSevenConsecutiveDays(int year, int month)
    {
        var grid = new CalendarMonth(year, month, SomeToday);
        var days = AllDays(grid);

        Assert.Equal(CalendarMonth.WEEKS_IN_GRID, grid.Weeks.Count);
        Assert.All(grid.Weeks, week => Assert.Equal(CalendarMonth.DAYS_IN_WEEK, week.Count));
        for (int i = 1; i < days.Count; i++)
            Assert.Equal(days[i - 1].Date.AddDays(1), days[i].Date);
    }

    [Theory]
    [InlineData(2026, 12)]
    [InlineData(2026, 2)]
    public void EveryColumn_IsTheSameWeekday(int year, int month)
    {
        var grid = new CalendarMonth(year, month, SomeToday);

        for (int column = 0; column < CalendarMonth.DAYS_IN_WEEK; column++)
        {
            var expected = grid.Weeks[0][column].Date.DayOfWeek;
            Assert.All(grid.Weeks, week => Assert.Equal(expected, week[column].Date.DayOfWeek));
        }
    }

    // --- Visible range -----------------------------------------------------------

    [Theory]
    [InlineData(2026, 12, "2026-11-30", "2027-01-10")]
    [InlineData(2026, 2, "2026-01-26", "2026-03-08")]
    public void VisibleRange_MatchesFirstAndLastCells(int year, int month, string first, string last)
    {
        var grid = new CalendarMonth(year, month, SomeToday);

        Assert.Equal(D(first), grid.FirstVisibleDate);
        Assert.Equal(D(last), grid.LastVisibleDate);
    }

    // --- Displayed month flag ----------------------------------------------------

    [Theory]
    [InlineData(2024, 2, 29)]   // leap year
    [InlineData(2026, 2, 28)]
    [InlineData(2026, 12, 31)]
    [InlineData(2026, 4, 30)]
    public void IsInDisplayedMonth_CoversExactlyTheMonth(int year, int month, int daysInMonth)
    {
        var grid = new CalendarMonth(year, month, SomeToday);
        var inMonth = AllDays(grid).Where(d => d.IsInDisplayedMonth).ToList();

        Assert.Equal(daysInMonth, inMonth.Count);
        Assert.All(inMonth, d => Assert.Equal((year, month), (d.Date.Year, d.Date.Month)));
        Assert.Equal(1, inMonth[0].Date.Day);
        Assert.Equal(daysInMonth, inMonth[^1].Date.Day);
    }

    [Fact]
    public void IsInDisplayedMonth_FalseForNeighbouringMonths()
    {
        var grid = new CalendarMonth(2026, 12, SomeToday);

        Assert.False(grid.Weeks[0][0].IsInDisplayedMonth);     // 30 Nov
        Assert.False(grid.Weeks[^1][^1].IsInDisplayedMonth);   // 10 Jan
    }

    // --- Today flag --------------------------------------------------------------

    [Theory]
    [InlineData(2026, 12, "2026-12-05")]   // inside the month
    [InlineData(2026, 12, "2026-11-30")]   // leading day from the previous month
    [InlineData(2026, 12, "2027-01-10")]   // last cell of the grid
    public void IsToday_FlagsOnlyToday_WhenInGrid(int year, int month, string today)
    {
        var grid = new CalendarMonth(year, month, D(today));
        var flagged = AllDays(grid).Where(d => d.IsToday).ToList();

        Assert.Single(flagged);
        Assert.Equal(D(today), flagged[0].Date);
    }

    [Theory]
    [InlineData(2026, 12, "2026-11-29")]   // the day before the grid starts
    [InlineData(2026, 12, "2027-01-11")]   // the day after the grid ends
    [InlineData(2026, 12, "2025-12-05")]   // same day and month, other year
    public void IsToday_NoneFlagged_WhenTodayOutsideGrid(int year, int month, string today)
    {
        var grid = new CalendarMonth(year, month, D(today));

        Assert.DoesNotContain(AllDays(grid), d => d.IsToday);
    }

    // --- Weekday order -----------------------------------------------------------

    [Fact]
    public void WeekdayOrder_IsMondayToSunday()
    {
        var grid = new CalendarMonth(2026, 12, SomeToday);

        Assert.Equal(
            [DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday, DayOfWeek.Saturday, DayOfWeek.Sunday],
            grid.WeekdayOrder);
    }

    [Theory]
    [InlineData(2026, 12)]
    [InlineData(2026, 2)]
    public void WeekdayOrder_MatchesTheGridColumns(int year, int month)
    {
        var grid = new CalendarMonth(year, month, SomeToday);

        for (int column = 0; column < CalendarMonth.DAYS_IN_WEEK; column++)
            Assert.Equal(grid.Weeks[0][column].Date.DayOfWeek, grid.WeekdayOrder[column]);
    }

    // --- Next and Previous -------------------------------------------------------

    [Theory]
    [InlineData(2026, 12, 2027, 1)]   // across the year end
    [InlineData(2026, 1, 2026, 2)]
    [InlineData(2026, 6, 2026, 7)]
    public void Next_IsTheFollowingMonth(int year, int month, int nextYear, int nextMonth)
    {
        var next = new CalendarMonth(year, month, SomeToday).Next(SomeToday);

        Assert.Equal((nextYear, nextMonth), (next.Year, next.Month));
    }

    [Theory]
    [InlineData(2026, 1, 2025, 12)]   // across the year start
    [InlineData(2026, 12, 2026, 11)]
    [InlineData(2026, 3, 2026, 2)]
    public void Previous_IsTheMonthBefore(int year, int month, int prevYear, int prevMonth)
    {
        var previous = new CalendarMonth(year, month, SomeToday).Previous(SomeToday);

        Assert.Equal((prevYear, prevMonth), (previous.Year, previous.Month));
    }

    [Fact]
    public void Next_FlagsTheTodayItIsGiven()
    {
        var grid = new CalendarMonth(2026, 12, D("2026-12-31"));

        var next = grid.Next(D("2027-01-15"));   // e.g. the app stayed open past midnight

        var flagged = Assert.Single(next.Weeks.SelectMany(w => w), d => d.IsToday);
        Assert.Equal(D("2027-01-15"), flagged.Date);
    }

    // --- Constructor -------------------------------------------------------------

    [Theory]
    [InlineData(2026, 12)]
    [InlineData(2027, 1)]
    public void Constructor_StoresYearAndMonth(int year, int month)
    {
        var grid = new CalendarMonth(year, month, SomeToday);

        Assert.Equal((year, month), (grid.Year, grid.Month));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(13)]
    public void Constructor_RejectsInvalidMonth(int month)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new CalendarMonth(2026, month, SomeToday));
    }
}
