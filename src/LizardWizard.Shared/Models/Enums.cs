using System;
using System.Collections.Generic;
using System.Text;

namespace LizardWizard.Shared.Models
{
    public enum ESpecies
    {
        LeopardGecko = 0,
        BeardedDragon = 1
    }

    public enum ESex
    {
        Unknown = 0,
        Male = 1,
        Female = 2
    }

    public enum ELifeStage
    {
        Baby = 0, 
        Juvenile = 1,
        Adult = 2,
    }

    public enum EStatus
    {
        Alive = 0,
        Deceased = 1,
        Rehomed = 2,
    }

    public enum EBirthDatePrecision
    {
        Exact = 0, // Born on 5.5.2025
        Month = 1, // "about 4 months old" date is CurrentTime - 4 months defaulting to the 1st
        Year = 2, // "about 3 years old"  date is CurrentTime - 3 years defaulting to the 1st of January
    }

    public enum ETrackingModule
    {
        Feeding = 0,
        Supplements = 1,
        Weight = 2,
        Poop = 3
    }

    public enum EFoodUnit
    {
        Count = 0,
        Portion = 1
    }

    public enum EFeedingOutcome
    {
        Fed = 0,
        Refused = 1,
    }

    public enum EWeightUnit
    {
        Milligram = 0,
        Gram = 1,
        Kilogram = 2,
        Ounce = 3,
        Pound = 4,

    }
}
