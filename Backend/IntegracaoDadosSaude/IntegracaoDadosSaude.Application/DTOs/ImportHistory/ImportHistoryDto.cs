using IntegracaoDadosSaude.Domain.Enums;

namespace IntegracaoDadosSaude.Application.DTOs.ImportHistory
{
    public class ImportHistoryDto
    {
        public Guid Id { get; set; }

        public Guid ExecutionId { get; set; }

        public string FileName { get; set; } = string.Empty;

        public string? SourceBundleId { get; set; }

        public string? FileHash { get; set; }

        public ImportStatus Status { get; set; }

        public int InsertedCount { get; set; }

        public int IgnoredCount { get; set; }

        public int RejectedCount { get; set; }

        public long? DurationMs { get; set; }

        public string? ErrorMessage { get; set; }

        public DateTime CreatedAt { get; set; }

        public long TotalProcessed =>
            (long)InsertedCount + IgnoredCount + RejectedCount;
    }
}