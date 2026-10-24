namespace IntegracaoDadosSaude.Application.DTOs.Clinical.Immunization
{
    public class ImmunizationDto
    {
        public Guid Id { get; set; }

        public Guid PatientId { get; set; }

        public Guid ProfessionalId { get; set; }

        public Guid OrganizationId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public DateTime AdministeredAt { get; set; }

        public DateTime RecordedAt { get; set; }

        public bool IsActive { get; set; }
    }
}
