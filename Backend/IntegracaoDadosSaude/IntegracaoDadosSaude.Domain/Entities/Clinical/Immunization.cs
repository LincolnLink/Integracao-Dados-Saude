namespace IntegracaoDadosSaude.Domain.Entities.Clinical
{
    public class Immunization
    {
        public Guid Id { get; set; }

        public Guid PatientId { get; set; }
        public Patient Patient { get; set; } = null!;

        public Guid ProfessionalId { get; set; }
        public Professional Professional { get; set; } = null!;

        public Guid OrganizationId { get; set; }
        public Organization Organization { get; set; } = null!;

        public string VaccineName { get; set; } = string.Empty;

        public string? Dose { get; set; }

        public string? LotNumber { get; set; }

        public DateTime AdministeredAt { get; set; }

        public DateTime RecordedAt { get; set; } = DateTime.UtcNow;

        public bool IsActive { get; set; } = true;
    }
}