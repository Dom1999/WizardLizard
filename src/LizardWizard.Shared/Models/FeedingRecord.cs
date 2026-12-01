using System;
using System.Collections.Generic;
using System.Text;

namespace LizardWizard.Shared.Models
{
    public record FeedingRecord
    {
        required public FeedingEntry FeedingEntry { get; init; }

        required public IReadOnlyList<FoodLine> FoodLines { get; init; }

        required public IReadOnlyList<SupplementLine> SupplementLines { get; init; }
    }
}
