
using IntegracaoDadosSaude.Application.DTOs.Patient;
using IntegracaoDadosSaude.Domain.Entities;

namespace IntegracaoDadosSaude.Application.Interfaces
{
    public interface IPatientService
    {
        Task<IEnumerable<PatientDto>> GetAllAsync();

        Task<PatientDto?> GetByIdAsync(Guid id);

        Task<PatientDto?> GetByIdentifierAsync( string system, string value);

        Task<PatientDto> CreateAsync(CreatePatientDto dto);

        Task<bool> ImportAsync(PatientDto dto);

        Task<bool> UpdateAsync(Guid id, UpdatePatientDto dto);

        Task<bool> DeactivateAsync(Guid id);

    }
}
