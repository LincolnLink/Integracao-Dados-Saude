namespace IntegracaoDadosSaude.Domain.Entities
{
    public class Institution
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Cnpj { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Professional> Professionals { get; set; } = new List<Professional>();
    }
}
