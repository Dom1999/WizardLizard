using System;
using System.Collections.Generic;
using System.Text;

namespace LizardWizard.Shared.Models
{
    public class ReptileNote : BaseEntity
    {
        required public Guid ReptileId { get; init; }
        public string? Title { get; set; }
        required public string Body { get; set; }
    }
}
