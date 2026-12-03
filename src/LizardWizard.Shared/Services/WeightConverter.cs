using LizardWizard.Shared.Models;
using LizardWizard.Shared.Validation;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Text;



namespace LizardWizard.Shared.Services
{

    //Units offered: mg, g, kg, oz, lb.

    public static class WeightConverter
    {
        const decimal MILLIGRAMS_TO_GRAMS = 1000M;
        const decimal MILLIGRAMS_TO_KILOGRAMS = 1000000M;
        const decimal MILLIGRAMS_TO_OUNCE = 28349.523125M;
        const decimal MILLIGRAMS_TO_POUNDS = 453592.37M;
      
        public static int ToMiligrams(decimal amount, EWeightUnit unit)
        {
            decimal conversion = GetMgConversion(unit);

            //Capped before multiplying, so neither decimal nor int can overflow
            if (amount <= 0)
                return 0;
            if (amount >= ValidationLimits.WEIGHT_MAX_MG / conversion)
                return ValidationLimits.WEIGHT_MAX_MG;

            return Decimal.ToInt32(amount * conversion);
        }
      
        public static decimal FromMiligrams(decimal amount, EWeightUnit unit)
        {
            decimal conversion = GetMgConversion(unit);
            return Decimal.Round(amount / conversion, 2);
        }

        private static decimal GetMgConversion(EWeightUnit unit)
        {
            switch (unit)
            {
                case EWeightUnit.Milligram:
                    return 1M;
                case EWeightUnit.Gram:
                    return MILLIGRAMS_TO_GRAMS;
                case EWeightUnit.Kilogram:
                    return MILLIGRAMS_TO_KILOGRAMS;
                case EWeightUnit.Ounce:
                    return MILLIGRAMS_TO_OUNCE;
                case EWeightUnit.Pound:
                    return MILLIGRAMS_TO_POUNDS;
                    
            }

            throw new ArgumentOutOfRangeException();

        }
     
    }
}
