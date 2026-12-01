using System;
using System.Collections.Generic;
using System.Text;

namespace LizardWizard.Shared.Models
{
    public class FoodLine : BaseEntity
    {
        required public Guid FeedingEntryId { get; init; }

        required public Guid FoodItemId { get; init; }

        public int? Quantity { get; set; }
    }
}
