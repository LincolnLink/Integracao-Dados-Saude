namespace IntegracaoDadosSaude.Domain.Entities
{
    public class PractitionerIdentifier
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid PractitionerId { get; set; }

        public Practitioner Practitioner { get; set; } = null!;

        public string System { get; set; } = string.Empty;

        public string Value { get; set; } = string.Empty;
    }
}
