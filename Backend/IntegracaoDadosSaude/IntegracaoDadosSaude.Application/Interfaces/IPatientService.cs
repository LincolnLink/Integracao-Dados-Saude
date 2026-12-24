
using IntegracaoDadosSaude.Application.DTOs.Patient;

namespace IntegracaoDadosSaude.Application.Interfaces
{
    public interface IPatientService
    {
        Task<IEnumerable<PatientDto>> GetAllAsync();

        Task<PatientDto?> GetByIdAsync(Guid id);

        Task<PatientDto?> GetByIdentifierAsync(
            string system,
            string value);

        Task<PatientDto> CreateAsync(CreatePatientDto dto);

        Task<bool> UpdateAsync(Guid id, UpdatePatientDto dto);
    }
}
