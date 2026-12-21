namespace IntegracaoDadosSaude.Domain.Entities
{
    public class PractitionerName
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid PractitionerId { get; set; }

        public Practitioner Practitioner { get; set; } = null!;

        public string? Use { get; set; }

        public string? Text { get; set; }

        public string? Family { get; set; }

        public List<string> Given { get; set; } = new();

        public List<string> Prefix { get; set; } = new();

        public List<string> Suffix { get; set; } = new();
    }
}
