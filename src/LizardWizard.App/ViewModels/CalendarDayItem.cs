using LizardWizard.Shared.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace LizardWizard.App.ViewModels
{
    public sealed class CalendarDayItem
    {
        public DateOnly Date { get; }

        public string DayNumber { get; }

        public bool IsInDisplayedMonth { get; }

        public bool IsToday { get; }

        public int Row { get; }

        public int Column { get; }


        public CalendarDayItem(CalendarDay Day, int Row, int Column)
        {
            this.Date = Day.Date;
            this.DayNumber = Day.Date.Day.ToString();
            this.IsInDisplayedMonth = Day.IsInDisplayedMonth;
            this.IsToday = Day.IsToday;
            this.Row = Row;
            this.Column = Column;
        }


    }
}
