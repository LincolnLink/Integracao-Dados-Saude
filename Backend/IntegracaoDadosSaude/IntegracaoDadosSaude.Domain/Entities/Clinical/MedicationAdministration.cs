namespace IntegracaoDadosSaude.Domain.Entities.Clinical
{
    public class MedicationAdministration
    {
        public Guid Id { get; set; }

        public Guid PatientId { get; set; }
        public Patient Patient { get; set; } = null!;

        public Guid? EncounterId { get; set; }
        public Encounter? Encounter { get; set; }

        public string Status { get; set; } = string.Empty;

        public string? MedicationCodeSystem { get; set; }
        public string? MedicationCode { get; set; }
        public string? MedicationDisplay { get; set; }
        public string? MedicationText { get; set; }

        public DateTimeOffset EffectiveDateTime { get; set; }

        public Guid? ReasonConditionId { get; set; }
        public Condition? ReasonCondition { get; set; }
    }
}
