namespace IntegracaoDadosSaude.Domain.Entities.Clinical
{
    /// <summary>
    /// Prescrição médica
    /// </summary>
    public class MedicationRequest
    {
        public Guid Id { get; set; }

        public Guid PatientId { get; set; }
        public Patient Patient { get; set; } = null!;

        public Guid? EncounterId { get; set; }
        public Encounter? Encounter { get; set; }

        public Guid? RequesterPractitionerId { get; set; }
        public Practitioner? RequesterPractitioner { get; set; }

        public Guid? MedicationId { get; set; }
        public Medication? Medication { get; set; }

        public string? MedicationCodeSystem { get; set; }
        public string? MedicationCode { get; set; }
        public string? MedicationDisplay { get; set; }

        public string Status { get; set; } = string.Empty;
        public string Intent { get; set; } = string.Empty;

        public DateTime? AuthoredOn { get; set; }

        public string? DosageInstructionText { get; set; }
    }
}
