using IntegracaoDadosSaude.Domain.Entities;

namespace IntegracaoDadosSaude.Domain.Interfaces
{
    public interface IPatientConsentRepository
    {
        Task<IEnumerable<PatientConsent>> GetByPatientIdAsync(Guid patientId);

        Task<PatientConsent?> GetActiveConsentByPatientIdAsync(Guid patientId);

        Task AddAsync(PatientConsent patientConsent);

        Task UpdateAsync(PatientConsent patientConsent);
    }
}
