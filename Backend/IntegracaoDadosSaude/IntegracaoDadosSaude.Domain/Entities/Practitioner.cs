namespace IntegracaoDadosSaude.Domain.Entities
{
    public class Practitioner
    {
        public Guid Id { get; set; }

        public ICollection<PractitionerIdentifier> Identifier { get; set; }
            = new List<PractitionerIdentifier>();

        public bool? Active { get; set; }

        public ICollection<PractitionerName> Name { get; set; }
            = new List<PractitionerName>();

        public ICollection<PractitionerTelecom> Telecom { get; set; }
            = new List<PractitionerTelecom>();

        public ICollection<PractitionerAddress> Address { get; set; }
            = new List<PractitionerAddress>();

        public string? Gender { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<PractitionerRole> PractitionerRoles { get; set; }
            = new List<PractitionerRole>();
    }
}
