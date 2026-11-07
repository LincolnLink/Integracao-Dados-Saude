namespace IntegracaoDadosSaude.Application.DTOs.Clinical.Allergy
{
    public class CreateAllergyIntoleranceDto
    {
        public Guid PatientId { get; set; }

        public Guid ProfessionalId { get; set; }

        public Guid OrganizationId { get; set; }

        public string Substance { get; set; } = string.Empty;

        public string? Description { get; set; }
    }
}
