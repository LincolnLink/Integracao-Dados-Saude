namespace IntegracaoDadosSaude.Domain.Entities.Clinical
{
    /// <summary>
    /// Informações de internação e alta hospitalar
    /// </summary>
    public class EncounterHospitalization
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid EncounterId { get; set; }

        public Encounter Encounter { get; set; } = null!;

        public string? DischargeDispositionSystem { get; set; }

        public string? DischargeDispositionCode { get; set; }

        public string? DischargeDispositionDisplay { get; set; }

        public string? DischargeDispositionText { get; set; }
    }
}
