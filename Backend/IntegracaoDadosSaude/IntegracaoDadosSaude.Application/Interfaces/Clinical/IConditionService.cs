using IntegracaoDadosSaude.Application.DTOs.Clinical.Condition;

namespace IntegracaoDadosSaude.Application.Interfaces.Clinical
{
    public interface IConditionService
    {
        Task<IEnumerable<ConditionDto>> GetByPatientIdAsync(Guid patientId);

        Task<ConditionDto?> GetByIdAsync(Guid id);

        Task<ConditionDto> CreateAsync(CreateConditionDto dto);

        Task<bool> UpdateAsync(Guid id, UpdateConditionDto dto);
    }
}
