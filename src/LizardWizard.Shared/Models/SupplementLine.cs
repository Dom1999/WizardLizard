using System;
using System.Collections.Generic;
using System.Text;

namespace LizardWizard.Shared.Models
{
    public class SupplementLine : BaseEntity
    {
        required public Guid FeedingEntryId { get; init; }

        required public Guid SupplementId { get; init; }

        public Guid? FoodLineId { get; set; }

        public int? Amount { get; set; }
    }
}
