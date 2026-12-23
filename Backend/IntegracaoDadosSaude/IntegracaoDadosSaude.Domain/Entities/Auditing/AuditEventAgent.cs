namespace IntegracaoDadosSaude.Domain.Entities.Auditing
{
    /// <summary>
    /// Exemplo: quando Carlos abrir um prontuário, essa estrutura poderá 
    /// identificar o profissional responsável. AltId também permite registrar
    /// uma identificação alternativa de usuário.
    /// </summary>
    public class AuditEventAgent
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid AuditEventId { get; set; }
        public AuditEvent AuditEvent { get; set; } = null!;

        public string? WhoReference { get; set; }

        public string? AltId { get; set; }
        public string? Name { get; set; }

        public bool Requestor { get; set; }

        public string? TypeSystem { get; set; }
        public string? TypeCode { get; set; }
        public string? TypeDisplay { get; set; }
    }
}

