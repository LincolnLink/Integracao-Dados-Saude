namespace IntegracaoDadosSaude.Domain.Entities
{
    public class OrganizationTelecom
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid OrganizationId { get; set; }

        public Organization Organization { get; set; } = null!;

        public string? System { get; set; }

        public string? Value { get; set; }

        public string? Use { get; set; }
    }
}
