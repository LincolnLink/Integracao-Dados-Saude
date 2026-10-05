namespace IntegracaoDadosSaude.Domain.Entities
{
    public class PatientConsent
    {
        public Guid Id { get; set; }

        public Guid PatientId { get; set; }
        public Patient Patient { get; set; } = null!;

        public Guid InstitutionId { get; set; }
        public Institution Institution { get; set; } = null!;

        public bool IsGranted { get; set; }

        public DateTime GrantedAt { get; set; }

        public DateTime? RevokedAt { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    }
}
