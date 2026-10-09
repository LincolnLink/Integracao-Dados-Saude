namespace IntegracaoDadosSaude.Application.DTOs.Clinical.Allergy
{
    public class UpdateAllergyDto
    {
        public string Substance { get; set; } = string.Empty;

        public string? Description { get; set; }

        public bool IsActive { get; set; }
    }
}
