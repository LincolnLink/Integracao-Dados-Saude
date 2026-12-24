using IntegracaoDadosSaude.Application.DTOs.ImportHistory;

namespace IntegracaoDadosSaude.Application.Interfaces
{
    public interface IImportHistoryService
    {
        Task<Guid> StartAsync(
            StartImportHistoryDto dto);

        Task FinishAsync(
            Guid id,
            FinishImportHistoryDto dto);

        Task<Guid> RegisterSkippedAsync(
            StartImportHistoryDto dto,
            long durationMs);

        Task<bool> HasCompletedImportAsync(
            string fileHash);

        Task<ImportHistoryDto?> GetByIdAsync(
            Guid id);

        Task<IEnumerable<ImportHistoryDto>> GetByExecutionIdAsync(
            Guid executionId);

        Task<IEnumerable<ImportHistoryDto>> GetByPeriodAsync(
            DateTime startDate,
            DateTime endDate);
    }
}