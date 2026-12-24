namespace IntegracaoDadosSaude.Application.DTOs.ImportHistory
{
    public class StartImportHistoryDto
    {
        public Guid ExecutionId { get; set; }

        public string FileName { get; set; } = string.Empty;

        public string? SourceBundleId { get; set; }

        public string? FileHash { get; set; }
    }
}