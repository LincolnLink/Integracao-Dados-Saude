namespace IntegracaoDadosSaude.Domain.Entities.Auditing
{
    /// <summary>
    /// Auditoria de eventos
    /// </summary>
    public class AuditEvent
    {
        public Guid Id { get; set; }

        public string TypeSystem { get; set; } = string.Empty;
        public string TypeCode { get; set; } = string.Empty;
        public string? TypeDisplay { get; set; }

        public string? Action { get; set; }
        public string? Outcome { get; set; }

        public DateTimeOffset Recorded { get; set; }
            = DateTimeOffset.UtcNow;

        /// <summary>
        /// O SourceObserverReference representará AuditEvent.source.observer, 
        /// identificando a entidade que detectou ou registrou o evento. Na Etapa 3, 
        /// definiremos a referência FHIR válida para nossa aplicação.
        /// </summary>
        public string SourceObserverReference { get; set; }
            = string.Empty;

        public string? SourceSite { get; set; }

        public ICollection<AuditEventAgent> Agents { get; set; }
            = new List<AuditEventAgent>();

        public ICollection<AuditEventEntity> Entities { get; set; }
            = new List<AuditEventEntity>();
    }
}
