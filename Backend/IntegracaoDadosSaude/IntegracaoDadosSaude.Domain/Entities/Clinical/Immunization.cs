namespace IntegracaoDadosSaude.Domain.Entities.Clinical
{
    public class Immunization
    {
        public Guid Id { get; set; }

        public Guid PatientId { get; set; }
        public Patient Patient { get; set; } = null!;

        public Guid? EncounterId { get; set; }
        public Encounter? Encounter { get; set; }

        public string Status { get; set; } = string.Empty;

        public string? VaccineCodeSystem { get; set; }
        public string? VaccineCodeValue { get; set; }
        public string? VaccineCodeDisplay { get; set; }
        public string? VaccineCodeText { get; set; }

        public DateTimeOffset OccurrenceDateTime { get; set; }

        public bool PrimarySource { get; set; }
    }
}