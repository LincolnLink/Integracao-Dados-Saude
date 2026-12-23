namespace IntegracaoDadosSaude.Domain.Entities.Auditing
{
    /// <summary>
    /// Exemplo: Carlos consultou Patient/123. Essa referência ficará associada ao evento.
    /// </summary>
    public class AuditEventEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid AuditEventId { get; set; }
        public AuditEvent AuditEvent { get; set; } = null!;

        public string? WhatReference { get; set; }

        public string? Name { get; set; }
        public string? Description { get; set; }
    }
}
