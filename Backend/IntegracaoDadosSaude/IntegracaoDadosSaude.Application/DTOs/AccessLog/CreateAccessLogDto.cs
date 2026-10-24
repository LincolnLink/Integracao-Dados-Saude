namespace IntegracaoDadosSaude.Application.DTOs.AccessLog
{
    public class CreateAccessLogDto
    {
        public Guid PatientId { get; set; }

        public Guid ProfessionalId { get; set; }

        public Guid OrganizationId { get; set; }

        public string Action { get; set; } = string.Empty;

        public string ResourceType { get; set; } = string.Empty;
    }
}
