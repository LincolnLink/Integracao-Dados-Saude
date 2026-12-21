namespace IntegracaoDadosSaude.Domain.Entities
{
    public class PractitionerTelecom
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid PractitionerId { get; set; }

        public Practitioner Practitioner { get; set; } = null!;

        public string? System { get; set; }

        public string? Value { get; set; }

        public string? Use { get; set; }
    }
}
