using LizardWizard.Shared.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace LizardWizard.Shared.Repositories
{
    public interface IReptileRepository
    {
        public Task<IReadOnlyList<ReptileProfile>> GetAllAsync();
        public Task<ReptileProfile?> GetByIdAsync(Guid Id);
        public Task SaveAsync(ReptileProfile Reptile);
        public Task DeleteAsync(Guid Id);
    }
}
