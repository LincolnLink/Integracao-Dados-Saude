namespace IntegracaoDadosSaude.Domain.Entities.Clinical
{
    /// <summary>
    /// Tipo de atendimento, como consulta ou emergência
    /// </summary>
    public class EncounterType
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid EncounterId { get; set; }
        public Encounter Encounter { get; set; } = null!;

        public string? System { get; set; }

        public string? Code { get; set; }

        public string? Display { get; set; }

        public string? Text { get; set; }
    }
}
