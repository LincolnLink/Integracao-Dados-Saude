
using IntegracaoDadosSaude.Domain.Entities;

namespace IntegracaoDadosSaude.Domain.Interfaces.Repositories
{
    public interface IPatientConsentRepository : IGenericRepository<PatientConsent>
    {
        Task<IEnumerable<PatientConsent>> GetByPatientIdAsync(Guid patientId);

        Task<PatientConsent?> GetLatestByPatientAndInstitutionAsync(
            Guid patientId,
            Guid institutionId);
    }
}
