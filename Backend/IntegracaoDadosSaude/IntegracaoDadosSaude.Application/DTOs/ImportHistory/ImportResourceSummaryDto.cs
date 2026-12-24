namespace IntegracaoDadosSaude.Application.DTOs.ImportHistory
{
    public class ImportResourceSummaryDto
    {
        public Guid ExecutionId { get; set; }

        public Guid ImportHistoryId { get; set; }

        public string FileName { get; set; } = string.Empty;

        public string ResourceType { get; set; } = string.Empty;

        public int FoundCount { get; set; }

        public int InsertedCount { get; set; }

        public int IgnoredCount { get; set; }

        public int RejectedCount { get; set; }

        public int OutOfScopeCount { get; set; }

        public long TotalProcessed =>
            (long)InsertedCount + IgnoredCount + RejectedCount;
    }
}