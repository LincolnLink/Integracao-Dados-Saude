namespace IntegracaoDadosSaude.Domain.Filters
{
    public class AccessLogFilter
    {
        public Guid? ActorUserId { get; set; }

        public Guid? PatientId { get; set; }

        public Guid? PractitionerId { get; set; }

        public Guid? OrganizationId { get; set; }

        public Guid? ResourceId { get; set; }

        public string? ActorRole { get; set; }

        public string? Action { get; set; }

        public string? ResourceType { get; set; }

        public string? Outcome { get; set; }

        public string? RequestId { get; set; }

        public DateTimeOffset? StartDate { get; set; }

        public DateTimeOffset? EndDate { get; set; }

        public int Page { get; set; } = 1;

        public int PageSize { get; set; } = 20;
    }
}