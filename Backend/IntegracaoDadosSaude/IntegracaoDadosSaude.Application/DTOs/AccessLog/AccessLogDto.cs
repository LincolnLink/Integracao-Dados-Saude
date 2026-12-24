namespace IntegracaoDadosSaude.Application.DTOs.AccessLog
{
    public class AccessLogDto
    {
        public Guid Id { get; set; }

        public Guid? ActorUserId { get; set; }

        public string? ActorRole { get; set; }

        public Guid? PatientId { get; set; }

        public Guid? PractitionerId { get; set; }

        public Guid? OrganizationId { get; set; }

        public string Action { get; set; } = string.Empty;

        public string ResourceType { get; set; } = string.Empty;

        public Guid? ResourceId { get; set; }

        public string Outcome { get; set; } = string.Empty;

        public DateTimeOffset OccurredAt { get; set; }

        public string RequestId { get; set; } = string.Empty;
    }
}