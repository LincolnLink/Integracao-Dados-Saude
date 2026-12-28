
using IntegracaoDadosSaude.Application.DTOs.Encounter;

namespace IntegracaoDadosSaude.Application.Interfaces
{
    public interface IEncounterService
    {
        Task<bool> ImportAsync(Guid id, CreateEncounterDto dto);

        Task<IEnumerable<EncounterDto>> GetAllAsync();

        Task<EncounterDto?> GetByIdAsync(Guid id);

        Task<IEnumerable<EncounterDto>> GetByPatientIdAsync(
            Guid patientId);

        Task<EncounterDto> CreateAsync(CreateEncounterDto dto);

        Task<bool> UpdateAsync(Guid id, UpdateEncounterDto dto);
    }
}
