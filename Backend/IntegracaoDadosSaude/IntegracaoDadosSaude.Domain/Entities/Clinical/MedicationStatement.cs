namespace IntegracaoDadosSaude.Domain.Entities.Clinical
{
    /// <summary>
    /// Histórico de uso
    /// </summary>
    public class MedicationStatement
    {
        public Guid Id { get; set; }

        public Guid PatientId { get; set; }
        public Patient Patient { get; set; } = null!;

        public Guid? EncounterId { get; set; }
        public Encounter? Encounter { get; set; }

        public Guid? MedicationId { get; set; }
        public Medication? Medication { get; set; }

        public string? MedicationCodeSystem { get; set; }
        public string? MedicationCode { get; set; }
        public string? MedicationDisplay { get; set; }

        public string Status { get; set; } = string.Empty;

        public DateTime? EffectivePeriodStart { get; set; }
        public DateTime? EffectivePeriodEnd { get; set; }

        public DateTime? DateAsserted { get; set; }

        public string? DosageText { get; set; }
    }
}
