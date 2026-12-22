namespace IntegracaoDadosSaude.Domain.Entities
{
    public class OrganizationIdentifier
    {
        public Guid Id { get; set; }

        public Guid OrganizationId { get; set; }

        public Organization Organization { get; set; } = null!;

        public string System { get; set; } = string.Empty;

        public string Value { get; set; } = string.Empty;
    }
}
