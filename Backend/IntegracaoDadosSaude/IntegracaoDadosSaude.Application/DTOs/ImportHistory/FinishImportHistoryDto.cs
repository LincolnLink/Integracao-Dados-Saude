using IntegracaoDadosSaude.Domain.Enums;

namespace IntegracaoDadosSaude.Application.DTOs.ImportHistory
{
    public class FinishImportHistoryDto
    {
        public ImportStatus Status { get; set; }

        public int InsertedCount { get; set; }

        public int IgnoredCount { get; set; }

        public int RejectedCount { get; set; }

        public long DurationMs { get; set; }

        public string? ErrorMessage { get; set; }
    }
}