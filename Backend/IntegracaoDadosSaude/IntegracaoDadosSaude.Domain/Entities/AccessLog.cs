
namespace IntegracaoDadosSaude.Domain.Entities
{
    public class AccessLog
    {
        public Guid Id { get; set; }

        public Guid PatientId { get; set; }
        public Patient Patient { get; set; } = null!;

        public Guid PractitionerId { get; set; }
        public Practitioner Practitioner { get; set; } = null!;

        public Guid OrganizationId { get; set; }
        public IntegracaoDadosSaude.Domain.Entities.Organization Organization { get; set; } = null!;

        public string Action { get; set; } = string.Empty;

        public string ResourceType { get; set; } = string.Empty;

        public Guid? ResourceId { get; set; }

        public DateTime OccurredAt { get; set; } = DateTime.UtcNow;
    }
}
