using System;
using System.Collections.Generic;
using System.Text;

namespace LizardWizard.Shared.Models
{
    public class TrackingSetting : BaseEntity
    {
        required public Guid ReptileId { get; init; }

        required public ETrackingModule TrackingModule  { get; init; }

        public bool IsEnabled { get; set; } = false;
    }
}
