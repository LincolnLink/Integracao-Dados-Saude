namespace IntegracaoDadosSaude.Domain.Entities.Clinical
{
    public class Condition
    {
        public Guid Id { get; set; }

        public Guid PatientId { get; set; }
        public Patient Patient { get; set; } = null!;

        public Guid? EncounterId { get; set; }
        public Encounter? Encounter { get; set; }

        public string? ClinicalStatusSystem { get; set; }
        public string? ClinicalStatusCode { get; set; }

        public string? VerificationStatusSystem { get; set; }
        public string? VerificationStatusCode { get; set; }

        public string? CodeSystem { get; set; }
        public string? CodeValue { get; set; }
        public string? CodeDisplay { get; set; }
        public string? CodeText { get; set; }

        public DateTimeOffset? OnsetDateTime { get; set; }
        public DateTimeOffset? AbatementDateTime { get; set; }
        public DateTimeOffset? RecordedDate { get; set; }
    }
}
