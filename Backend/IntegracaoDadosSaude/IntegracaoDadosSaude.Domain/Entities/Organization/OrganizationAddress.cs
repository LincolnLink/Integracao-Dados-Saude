namespace IntegracaoDadosSaude.Domain.Entities
{
    public class OrganizationAddress
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid OrganizationId { get; set; }

        public Organization Organization { get; set; } = null!;

        public List<string> Line { get; set; } = new();

        public string? City { get; set; }

        public string? State { get; set; }

        public string? PostalCode { get; set; }

        public string? Country { get; set; }
    }
}
