namespace IntegracaoDadosSaude.Domain.Enums
{
    public enum ImportStatus
    {
        Processing = 1,
        Completed = 2,
        Partial = 3,
        Failed = 4,
        Skipped = 5,

        // Validação do recorte concluída sem erros. A importação clínica continua pendente.
        Validated = 6
    }
}
