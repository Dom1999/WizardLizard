using LizardWizard.Shared.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace LizardWizard.Shared.Services
{ 
    public record ReptileAge
    {
        public int Years;
        public int Months;
        public int Days;
        public EBirthDatePrecision BirthDatePrecision;   
        public int TotalMonths => Years * 12 + Months;
    }

    public static class LifeStageLimits
    {
        //Todo: check against care guide
        const int MONTHS_TILL_LEOPARD_GECKO_JUVENILE = 4;
        const int MONTHS_TILL_BEARDED_DRAGON_JUVENILE = 4;
        const int MONTHS_TILL_LEOPARD_GECKO_ADULT = 12;
        const int MONTHS_TILL_BEARDED_DRAGON_ADULT = 18;

        public static int JuvenileFromMonths(ESpecies Species)
        {
            switch (Species)
            {
                case ESpecies.LeopardGecko:
                    return MONTHS_TILL_LEOPARD_GECKO_JUVENILE;
                case ESpecies.BeardedDragon:
                    return MONTHS_TILL_BEARDED_DRAGON_JUVENILE;
            }

            throw new ArgumentOutOfRangeException();
        }

        public static int AdultFromMonths(ESpecies Species)
        {
            switch (Species)
            {
                case ESpecies.LeopardGecko:
                    return MONTHS_TILL_LEOPARD_GECKO_ADULT;
                case ESpecies.BeardedDragon:
                    return MONTHS_TILL_BEARDED_DRAGON_ADULT;
            }

            throw new ArgumentOutOfRangeException();
        }
    }

    public static class AgeCalculator
    {
        public static ReptileAge GetAge(DateOnly BirthDate, EBirthDatePrecision Precision, DateOnly Today)
        {
            if (BirthDate > Today)
                throw new ArgumentOutOfRangeException(nameof(BirthDate), "Birth date is in the future.");

            int totalMonths = (Today.Year - BirthDate.Year) * 12 + (Today.Month - BirthDate.Month);

            if (BirthDate.AddMonths(totalMonths) > Today)
                totalMonths--;

            int days = Today.DayNumber - BirthDate.AddMonths(totalMonths).DayNumber;

            int years = totalMonths / 12;
            int months = totalMonths % 12;

            return Precision switch
            {
                EBirthDatePrecision.Exact => new ReptileAge { Years = years, Months = months, Days = days, BirthDatePrecision = Precision },
                EBirthDatePrecision.Month => new ReptileAge { Years = years, Months = months, BirthDatePrecision = Precision },
                EBirthDatePrecision.Year => new ReptileAge { Years = years, BirthDatePrecision = Precision },
                _ => throw new ArgumentOutOfRangeException(nameof(Precision)),
            };
        }

        public static DateOnly BirthDateFromMonths(int months, DateOnly today)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(months);

            DateOnly date = today.AddMonths(-months);
            return new DateOnly(date.Year, date.Month, 1);
        }


        public static DateOnly BirthDateFromYears(int years, DateOnly today)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(years);

            return new DateOnly(today.Year - years, 1, 1);
        }
    }
}

