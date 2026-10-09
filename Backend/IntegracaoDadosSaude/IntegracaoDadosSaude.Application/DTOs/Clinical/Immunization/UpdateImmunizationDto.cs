namespace IntegracaoDadosSaude.Application.DTOs.Clinical.Immunization
{
    public class UpdateImmunizationDto
    {
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public DateTime AdministeredAt { get; set; }

        public bool IsActive { get; set; }
    }
}
