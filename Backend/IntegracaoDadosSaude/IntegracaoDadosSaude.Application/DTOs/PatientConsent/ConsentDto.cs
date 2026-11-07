namespace IntegracaoDadosSaude.Application.DTOs.PatientConsent
{
    public class ConsentDto
    {
        public Guid Id { get; set; }

        public Guid PatientId { get; set; }

        public bool IsGranted { get; set; }

        public DateTime GrantedAt { get; set; }

        public DateTime? RevokedAt { get; set; }
    }
}
