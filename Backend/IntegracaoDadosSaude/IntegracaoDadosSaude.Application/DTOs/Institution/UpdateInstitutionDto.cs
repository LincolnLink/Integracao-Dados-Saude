namespace IntegracaoDadosSaude.Application.DTOs.Institution
{
    public class UpdateInstitutionDto
    {
        public string Name { get; set; } = string.Empty;

        public string Cnpj { get; set; } = string.Empty;

        public bool IsActive { get; set; }
    }
}
