using System;
using System.Collections.Generic;
using System.Text;

namespace LizardWizard.Shared.Models
{
    public abstract class BaseEntity
    {
        public Guid Id { get; init; } = Guid.NewGuid();

        public DateTime CreatedAtUtc { get; init; } = DateTime.UtcNow;

        public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
        
        public bool IsDeleted { get; set; }
    }
}
