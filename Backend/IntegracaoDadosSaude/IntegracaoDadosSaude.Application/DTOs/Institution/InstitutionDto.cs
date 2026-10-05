namespace IntegracaoDadosSaude.Application.DTOs.Institution
{
    public class InstitutionDto
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Cnpj { get; set; } = string.Empty;

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
