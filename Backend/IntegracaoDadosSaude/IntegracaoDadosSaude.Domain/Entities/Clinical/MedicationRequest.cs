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

        public string Status { get; set; } = string.Empty;
        public string Intent { get; set; } = string.Empty;

        public string? MedicationCodeSystem { get; set; }
        public string? MedicationCode { get; set; }
        public string? MedicationDisplay { get; set; }
        public string? MedicationText { get; set; }

        public DateTimeOffset? AuthoredOn { get; set; }

        // Preserva o array dosageInstruction do FHIR.
        public string? DosageInstructionJson { get; set; }

        // Motivos da prescrição (Condition).
        public ICollection<Condition> ReasonConditions { get; set; }
            = new List<Condition>();
    }
}
