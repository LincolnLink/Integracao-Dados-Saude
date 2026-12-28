
using IntegracaoDadosSaude.Application.DTOs.Clinical.Condition;

namespace IntegracaoDadosSaude.Application.Interfaces.Clinical
{
    public interface IConditionService
    {
        Task<bool> ImportAsync(Guid id, CreateConditionDto dto);

        Task<IEnumerable<ConditionDto>> GetAllAsync();

        Task<ConditionDto?> GetByIdAsync(Guid id);

        Task<IEnumerable<ConditionDto>> GetByPatientIdAsync(
            Guid patientId);

        Task<IEnumerable<ConditionDto>> GetByEncounterIdAsync(
            Guid encounterId);

        Task<ConditionDto> CreateAsync(CreateConditionDto dto);

        Task<bool> UpdateAsync(Guid id, UpdateConditionDto dto);
    }
}
