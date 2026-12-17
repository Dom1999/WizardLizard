using LizardWizard.Shared.Models;
using LizardWizard.Shared.Repositories;
using LizardWizard.Shared.Validation;

namespace LizardWizard.App.Storage
{
    internal class SqliteReptileRepository : IReptileRepository
    {
        private AppDatabase _database;

        public SqliteReptileRepository(AppDatabase AppDatabase) 
        {
            _database = AppDatabase;
        }

        public async Task<IReadOnlyList<ReptileProfile>> GetAllAsync()
        {
            var connection = await _database.GetConnectionAsync();
            var loadedProfiles = await connection.Table<ReptileRow>().Where(row => !row.IsDeleted).ToListAsync();

            return loadedProfiles.Select(ReptileMapper.ToProfile).ToList();
        }

        public async Task<ReptileProfile?> GetByIdAsync(Guid Id)
        {
            var connection = await _database.GetConnectionAsync();
            var foundRow = await connection.Table<ReptileRow>().FirstOrDefaultAsync(row => row.Id == Id);

            if (foundRow != null && !foundRow.IsDeleted)
            {
                return ReptileMapper.ToProfile(foundRow);
            }


            return null;
        }

        public async Task DeleteAsync(Guid Id)
        {
            var connection = await _database.GetConnectionAsync();
            var row = await connection.FindAsync<ReptileRow>(Id);


            if (row == null)
            {
                return;
            }

            row.IsDeleted = true;
            row.UpdatedAtUtc = DateTime.UtcNow;
            await connection.UpdateAsync(row);
        }

        public async Task SaveAsync(ReptileProfile Reptile)
        {
            var validationResult = ReptileValidator.Validate(Reptile, DateOnly.FromDateTime(DateTime.Today));
            if (!validationResult.IsValid) {
                throw new ValidationException(validationResult);
            }

            Reptile.UpdatedAtUtc = DateTime.UtcNow;

            var connection = await _database.GetConnectionAsync();
            var reptileRow = ReptileMapper.ToRow(Reptile);
            await connection.InsertOrReplaceAsync(reptileRow);
        }
    }
}
