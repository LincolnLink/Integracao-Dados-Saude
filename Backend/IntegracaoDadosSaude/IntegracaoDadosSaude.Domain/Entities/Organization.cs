namespace IntegracaoDadosSaude.Domain.Entities
{
    public class Organization
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = string.Empty;
                
        public bool Active { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<OrganizationIdentifier> Identifier { get; set; } = new List<OrganizationIdentifier>();

        public ICollection<Practitioner> Practitioners { get; set; } = new List<Practitioner>();
    }
}
