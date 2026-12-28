namespace IntegracaoDadosSaude.Importer.Configuration
{
    public class ImportSettings
    {
        public const string SectionName = "ImportSettings";

        public string InputDirectory { get; set; } = "Entrada";

        public string ReportDirectory { get; set; } = "Relatorios";

        public int MaxFiles { get; set; } = 15;
    }
}