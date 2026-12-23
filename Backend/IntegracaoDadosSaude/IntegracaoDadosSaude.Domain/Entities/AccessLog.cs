
namespace IntegracaoDadosSaude.Domain.Entities
{
    public class AccessLog
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        // Conta que realizou a operação (Identity).
        public Guid? ActorUserId { get; set; }

        // Contexto do acesso.
        public Guid? PatientId { get; set; }
        public Patient? Patient { get; set; }

        public Guid? PractitionerId { get; set; }
        public Practitioner? Practitioner { get; set; }

        public Guid? OrganizationId { get; set; }
        public Organization? Organization { get; set; }

        // Operação realizada.
        public string Action { get; set; } = string.Empty;

        public string ResourceType { get; set; } = string.Empty;

        public Guid? ResourceId { get; set; }

        // Ex.: success, denied, error.
        public string Outcome { get; set; } = string.Empty;

        public DateTimeOffset OccurredAt { get; set; }
            = DateTimeOffset.UtcNow;

        public string? ActorRole { get; set; }
        public string RequestId { get; set; } = string.Empty;
    }
}
