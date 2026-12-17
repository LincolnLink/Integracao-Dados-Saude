namespace IntegracaoDadosSaude.Domain.Entities
{
    public class Practitioner
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string CouncilType { get; set; } = string.Empty;

        public string RegistrationNumber { get; set; } = string.Empty;

        public string RegistrationState { get; set; } = string.Empty;

        public string Specialty { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
                
        public ICollection<PractitionerRole> PractitionerRoles { get; set; }
    = new List<PractitionerRole>();
    }
}
