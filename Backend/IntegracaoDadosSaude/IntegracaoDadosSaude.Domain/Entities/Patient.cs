namespace IntegracaoDadosSaude.Domain.Entities
{
    public class Patient
    {
        public Guid Id { get; set; }

        public string Cpf { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public DateOnly BirthDate { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
