using System;
using System.Collections.Generic;
using System.Text;

namespace LizardWizard.Shared.Models
{
    public class PoopEntry : BaseEntity
    {
        required public Guid ReptileId { get; init; }

        required public DateOnly Date { get; set; }

        public string? Note { get; set; }

        public string? ImageFileName { get; set; }
    }
}
