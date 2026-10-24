namespace IntegracaoDadosSaude.Application.DTOs.Clinical.Immunization
{
    public class CreateImmunizationDto
    {
        public Guid PatientId { get; set; }

        public Guid ProfessionalId { get; set; }

        public Guid OrganizationId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public DateTime AdministeredAt { get; set; }
    }
}
