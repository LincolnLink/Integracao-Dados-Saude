
namespace IntegracaoDadosSaude.Domain.Entities.Clinical
{
    /// <summary>
    /// Motivo do atendimento, como uma doença ou sintoma
    /// </summary>
    public class EncounterReasonCode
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
