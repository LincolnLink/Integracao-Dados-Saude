namespace IntegracaoDadosSaude.Domain.Entities.Clinical
{
    public class Medication
    {
        public Guid Id { get; set; }

        public Guid PatientId { get; set; }
        public Patient Patient { get; set; } = null!;

        public Guid ProfessionalId { get; set; }
        public Practitioner Practitioner { get; set; } = null!;

        public Guid OrganizationId { get; set; }
        public Organization Organization { get; set; } = null!;

        public string Name { get; set; } = string.Empty;

        public string? Dosage { get; set; }

        public string? Frequency { get; set; }

        public string? Description { get; set; }

        public DateTime RecordedAt { get; set; } = DateTime.UtcNow;

        public bool IsActive { get; set; } = true;
    }
}
