namespace IntegracaoDadosSaude.Domain.Entities
{
    /// <summary>
    /// Essa classe representa o CodeableConcept simplificado presente na amostra. Não é um recurso FHIR independente.
    /// </summary>
    public class OrganizationType
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid OrganizationId { get; set; }

        public Organization Organization { get; set; } = null!;

        public string? System { get; set; }

        public string? Code { get; set; }

        public string? Display { get; set; }

        public string? Text { get; set; }
    }
}
