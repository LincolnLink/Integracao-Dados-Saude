using IntegracaoDadosSaude.Domain.Entities;
using IntegracaoDadosSaude.Domain.Enums;

namespace IntegracaoDadosSaude.Domain.Interfaces.Repositories
{
    public interface IImportHistoryRepository
        : IGenericRepository<ImportHistory>
    {
        Task<bool> HasCompletedImportAsync(string fileHash);

        Task<ImportHistory?> GetLastByFileHashAsync(string fileHash);

        Task<ImportHistory?> GetByIdForUpdateAsync(Guid id);

        Task<List<ImportHistory>> GetByExecutionIdAsync(Guid executionId);

        Task<List<ImportHistory>> GetByStatusAsync(ImportStatus status);

        Task<List<ImportHistory>> GetByPeriodAsync(
            DateTime startDate,
            DateTime endDate);
    }
}