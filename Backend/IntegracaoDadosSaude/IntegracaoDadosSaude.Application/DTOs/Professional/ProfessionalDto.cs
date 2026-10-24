namespace IntegracaoDadosSaude.Application.DTOs.Professional
{
    public class ProfessionalDto
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// É o tipo de conselho profissional no qual o profissional de saúde está registrado.
        /// </summary>
        public string CouncilType { get; set; } = string.Empty;

        public string RegistrationNumber { get; set; } = string.Empty;

        public string RegistrationState { get; set; } = string.Empty;

        public Guid OrganizationId { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
