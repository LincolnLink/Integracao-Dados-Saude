using IntegracaoDadosSaude.Application.DTOs.Patient;

namespace IntegracaoDadosSaude.Application.Interfaces
{
    public interface IPatientService
    {
        Task<IEnumerable<PatientDto>> GetAllAsync();

        Task<PatientDto?> GetByIdAsync(Guid id);

        Task<PatientDto?> GetByCpfAsync(string cpf);

        Task<PatientDto> CreateAsync(CreatePatientDto dto);

        Task<bool> UpdateAsync(Guid id, UpdatePatientDto dto);
    }
}
