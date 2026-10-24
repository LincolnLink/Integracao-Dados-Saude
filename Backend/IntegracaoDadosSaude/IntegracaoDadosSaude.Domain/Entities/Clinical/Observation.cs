namespace IntegracaoDadosSaude.Domain.Entities.Clinical
{
    public class Observation
    {
        public Guid Id { get; set; }

        public Guid PatientId { get; set; }
        public Patient Patient { get; set; } = null!;

        public Guid ProfessionalId { get; set; }
        public Professional Professional { get; set; } = null!;

        public Guid OrganizationId { get; set; }
        public Organization Organization { get; set; } = null!;

        public string Type { get; set; } = string.Empty;

        public string Value { get; set; } = string.Empty;

        public string? Unit { get; set; }

        public string? Description { get; set; }

        public DateTime ObservedAt { get; set; }

        public DateTime RecordedAt { get; set; } = DateTime.UtcNow;

        public bool IsActive { get; set; } = true;
    }
}
