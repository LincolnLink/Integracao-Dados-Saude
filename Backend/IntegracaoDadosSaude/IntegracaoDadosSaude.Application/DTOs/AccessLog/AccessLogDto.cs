namespace IntegracaoDadosSaude.Application.DTOs.AccessLog
{
    public class AccessLogDto
    {
        public Guid Id { get; set; }

        public Guid PatientId { get; set; }

        public Guid ProfessionalId { get; set; }

        public Guid OrganizationId { get; set; }

        public string Action { get; set; } = string.Empty;

        public string ResourceType { get; set; } = string.Empty;

        public DateTime AccessedAt { get; set; }
    }
}
