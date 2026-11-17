namespace IntegracaoDadosSaude.Domain.Entities.Auditing
{
    public class ProvenanceTarget
    {
        public Guid Id { get; set; }

        public Guid ProvenanceId { get; set; }
        public Provenance Provenance { get; set; } = null!;

        public string Reference { get; set; }
            = string.Empty;
    }
}
