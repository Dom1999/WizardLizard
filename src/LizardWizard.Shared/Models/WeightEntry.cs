using System;
using System.Collections.Generic;
using System.Text;

namespace LizardWizard.Shared.Models
{
    public class WeightEntry : BaseEntity
    {
        required public Guid ReptileId { get; init; }
        
        required public DateOnly Date { get; set; }

        required public int WeightInMg { get; set; }

        required public EWeightUnit WeightUnit { get; set; }

        public string? Note { get; set; }
    }
}
