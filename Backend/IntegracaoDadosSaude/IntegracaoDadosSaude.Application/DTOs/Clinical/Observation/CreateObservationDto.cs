namespace IntegracaoDadosSaude.Application.DTOs.Clinical.Observation
{
    public class CreateObservationDto
    {
        public Guid PatientId { get; set; }

        public Guid ProfessionalId { get; set; }

        public Guid OrganizationId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }
    }
}
