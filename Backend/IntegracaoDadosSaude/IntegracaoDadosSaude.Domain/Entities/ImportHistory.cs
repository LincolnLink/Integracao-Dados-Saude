using IntegracaoDadosSaude.Domain.Enums;

namespace IntegracaoDadosSaude.Domain.Entities
{
    public class ImportHistory
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string FileName { get; set; } = string.Empty;

        public string? SourceBundleId { get; set; }

        public string? FileHash { get; set; }

        public ImportStatus Status { get; set; }
            = ImportStatus.Processing;

        public int InsertedCount { get; set; }

        public int IgnoredCount { get; set; }

        public int RejectedCount { get; set; }

        public string? ErrorMessage { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Guid ExecutionId { get; set; }

        public long? DurationMs { get; set; }
    }
}
