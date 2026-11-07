namespace IntegracaoDadosSaude.Application.DTOs.Clinical.Allergy
{
    public class AllergyIntoleranceDto
    {
        public Guid Id { get; set; }

        public Guid PatientId { get; set; }

        public Guid ProfessionalId { get; set; }

        public Guid OrganizationId { get; set; }

        public string Substance { get; set; } = string.Empty;

        public string? Description { get; set; }

        public DateTime RecordedAt { get; set; }

        public bool IsActive { get; set; }
    }
}
