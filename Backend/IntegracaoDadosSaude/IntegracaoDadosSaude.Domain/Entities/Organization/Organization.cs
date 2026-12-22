namespace IntegracaoDadosSaude.Domain.Entities
{
    public class Organization
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = string.Empty;
                
        public bool Active { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<OrganizationIdentifier> Identifier { get; set; } = new List<OrganizationIdentifier>();

        public ICollection<PractitionerRole> PractitionerRoles { get; set; } = new List<PractitionerRole>();

        public ICollection<OrganizationType> Type { get; set; } = new List<OrganizationType>();

        public ICollection<OrganizationAddress> Address { get; set; } = new List<OrganizationAddress>();

        public ICollection<OrganizationTelecom> Telecom { get; set; } = new List<OrganizationTelecom>();
    }
}
