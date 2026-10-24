namespace IntegracaoDadosSaude.Application.DTOs.Professional
{
    public class UpdateProfessionalDto
    {
        public string Name { get; set; } = string.Empty;

        public string CouncilType { get; set; } = string.Empty;

        public string RegistrationNumber { get; set; } = string.Empty;

        public string RegistrationState { get; set; } = string.Empty;

        public Guid OrganizationId { get; set; }

        public bool IsActive { get; set; }
    }
}
