using IntegracaoDadosSaude.Application.DTOs.PatientConsent;

namespace IntegracaoDadosSaude.Application.Interfaces
{
    public interface IPatientConsentService
    {
        Task<IEnumerable<PatientConsentDto>> GetByPatientIdAsync(Guid patientId);

        Task<PatientConsentDto?> GetByIdAsync(Guid id);

        Task<PatientConsentDto> CreateAsync(CreatePatientConsentDto dto);

        Task<bool> UpdateAsync(Guid id, UpdatePatientConsentDto dto);
    }
}
