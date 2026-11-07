using IntegracaoDadosSaude.Application.DTOs.PatientConsent;

namespace IntegracaoDadosSaude.Application.Interfaces
{
    public interface IPatientConsentService
    {
        Task<IEnumerable<ConsentDto>> GetByPatientIdAsync(Guid patientId);

        Task<ConsentDto?> GetByIdAsync(Guid id);

        Task<ConsentDto> CreateAsync(CreatePatientConsentDto dto);

        Task<bool> UpdateAsync(Guid id, UpdatePatientConsentDto dto);
    }
}
