namespace IntegracaoDadosSaude.Domain.Entities
{
    public class Patient
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public DateOnly? BirthDate { get; set; }

        public bool Active { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<PatientIdentifier> Identifier { get; set; }
    = new List<PatientIdentifier>();
    }
}
