using IntegracaoDadosSaude.Domain.Entities;

namespace IntegracaoDadosSaude.Domain.Entities.Clinical
{
    public class AllergyIntolerance
    {
        public Guid Id { get; set; }

        public Guid PatientId { get; set; }
        public Patient Patient { get; set; } = null!;

        public Guid ProfessionalId { get; set; }
        public Practitioner Practitioner { get; set; } = null!;

        public Guid OrganizationId { get; set; }
        public Organization Organization { get; set; } = null!;

        public string Substance { get; set; } = string.Empty;

        public string? Description { get; set; }

        public DateTime RecordedAt { get; set; } = DateTime.UtcNow;

        public bool IsActive { get; set; } = true;
    }
}
