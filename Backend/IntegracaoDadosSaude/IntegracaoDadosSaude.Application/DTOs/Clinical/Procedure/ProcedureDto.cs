namespace IntegracaoDadosSaude.Application.DTOs.Clinical.Procedure
{
    public class ProcedureDto
    {
        public Guid Id { get; set; }

        public Guid PatientId { get; set; }

        public Guid ProfessionalId { get; set; }

        public Guid OrganizationId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public DateTime PerformedAt { get; set; }

        public DateTime RecordedAt { get; set; }

        public bool IsActive { get; set; }
    }
}
