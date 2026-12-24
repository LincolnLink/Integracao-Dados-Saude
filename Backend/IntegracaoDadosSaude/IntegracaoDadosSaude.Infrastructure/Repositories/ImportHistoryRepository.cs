using IntegracaoDadosSaude.Domain.Entities;
using IntegracaoDadosSaude.Domain.Enums;
using IntegracaoDadosSaude.Domain.Interfaces.Repositories;
using IntegracaoDadosSaude.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace IntegracaoDadosSaude.Infrastructure.Repositories
{
    public class ImportHistoryRepository
        : GenericRepository<ImportHistory>, IImportHistoryRepository
    {
        public ImportHistoryRepository(AppDbContext context)
            : base(context)
        {
        }

        public async Task<bool> HasCompletedImportAsync(string fileHash)
        {
            return await _dbSet
                .AnyAsync(i =>
                    i.FileHash == fileHash &&
                    i.Status == ImportStatus.Completed);
        }

        public async Task<ImportHistory?> GetLastByFileHashAsync(
            string fileHash)
        {
            return await _dbSet
                .AsNoTracking()
                .Where(i => i.FileHash == fileHash)
                .OrderByDescending(i => i.CreatedAt)
                .ThenByDescending(i => i.Id)
                .FirstOrDefaultAsync();
        }

        public async Task<ImportHistory?> GetByIdForUpdateAsync(
            Guid id)
        {
            return await _dbSet
                .AsTracking()
                .FirstOrDefaultAsync(i => i.Id == id);
        }

        public async Task<List<ImportHistory>> GetByStatusAsync(
            ImportStatus status)
        {
            return await _dbSet
                .AsNoTracking()
                .Where(i => i.Status == status)
                .OrderByDescending(i => i.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<ImportHistory>> GetByPeriodAsync(
            DateTime startDate,
            DateTime endDate)
        {
            return await _dbSet
                .AsNoTracking()
                .Where(i =>
                    i.CreatedAt >= startDate &&
                    i.CreatedAt < endDate)
                .OrderByDescending(i => i.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<ImportHistory>> GetByExecutionIdAsync(Guid executionId)
        {
            return await _dbSet
                .AsNoTracking()
                .Where(i => i.ExecutionId == executionId)
                .OrderBy(i => i.CreatedAt)
                .ThenBy(i => i.Id)
                .ToListAsync();
        }
    }
}