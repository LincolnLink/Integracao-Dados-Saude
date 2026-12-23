
namespace IntegracaoDadosSaude.Domain.Entities.Auditing
{
    public class AuditEvent
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string TypeSystem { get; set; } = string.Empty;
        public string TypeCode { get; set; } = string.Empty;
        public string? TypeDisplay { get; set; }

        public string? Action { get; set; }
        public string? Outcome { get; set; }

        public DateTimeOffset Recorded { get; set; }
            = DateTimeOffset.UtcNow;

        public string SourceObserverReference { get; set; }
            = string.Empty;

        public string? SourceSite { get; set; }

        // Campo técnico interno, não é elemento FHIR.
        public string? RequestId { get; set; }

        public ICollection<AuditEventAgent> Agents { get; set; }
            = new List<AuditEventAgent>();

        public ICollection<AuditEventEntity> Entities { get; set; }
            = new List<AuditEventEntity>();
    }
}
