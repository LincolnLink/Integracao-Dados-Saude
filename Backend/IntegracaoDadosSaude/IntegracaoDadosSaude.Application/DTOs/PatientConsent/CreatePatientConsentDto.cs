namespace IntegracaoDadosSaude.Application.DTOs.PatientConsent
{
    public class CreatePatientConsentDto
    {
        public Guid PatientId { get; set; }

        public bool IsGranted { get; set; }
    }
}
