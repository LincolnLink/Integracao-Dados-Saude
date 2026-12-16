namespace IntegracaoDadosSaude.Domain.Entities
{
    public class Patient
    {
        public Guid Id { get; set; }

        public ICollection<PatientName> Name { get; set; }
            = new List<PatientName>();

        public string? Gender { get; set; }

        public DateOnly? BirthDate { get; set; }

        public bool Active { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<PatientIdentifier> Identifier { get; set; }
    = new List<PatientIdentifier>();
    }
}
