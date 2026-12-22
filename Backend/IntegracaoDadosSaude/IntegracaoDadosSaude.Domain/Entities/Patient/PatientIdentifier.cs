namespace IntegracaoDadosSaude.Domain.Entities
{
    public class PatientIdentifier
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid PatientId { get; set; }
        public Patient Patient { get; set; } = null!;

        public string System { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
    }
}
