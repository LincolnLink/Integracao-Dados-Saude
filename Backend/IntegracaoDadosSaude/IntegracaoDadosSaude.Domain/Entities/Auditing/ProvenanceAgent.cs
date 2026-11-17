namespace IntegracaoDadosSaude.Domain.Entities.Auditing
{
    /// <summary>
    /// Esse elemento identifica quem participou da atividade que produziu ou alterou a informação.
    /// O FHIR permite referenciar profissionais, organizações e outros tipos de agentes.Por isso, 
    /// começamos com referências FHIR, em vez de obrigar que toda pessoa seja um Practitioner do nosso banco.
    /// </summary>
    public class ProvenanceAgent
    {
        public Guid Id { get; set; }

        public Guid ProvenanceId { get; set; }
        public Provenance Provenance { get; set; } = null!;

        public string WhoReference { get; set; }
            = string.Empty;

        public string? OnBehalfOfReference { get; set; }

        public string? TypeSystem { get; set; }
        public string? TypeCode { get; set; }
        public string? TypeDisplay { get; set; }
    }
}
