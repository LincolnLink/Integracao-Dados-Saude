namespace IntegracaoDadosSaude.Domain.Entities.Auditing
{
    /// <summary>
    /// Essa classe registra a proveniência de informações. 
    /// No seu exemplo do Synthea já existe um Provenance, com referências 
    /// aos recursos e identificação dos agentes envolvidos.
    /// </summary>
    public class Provenance
    {
        public Guid Id { get; set; }

        public DateTimeOffset Recorded { get; set; }
            = DateTimeOffset.UtcNow;

        public string? ActivitySystem { get; set; }
        public string? ActivityCode { get; set; }
        public string? ActivityDisplay { get; set; }

        public ICollection<ProvenanceAgent> Agents { get; set; }
            = new List<ProvenanceAgent>();

        public ICollection<ProvenanceTarget> Targets { get; set; }
            = new List<ProvenanceTarget>();
    }
}
