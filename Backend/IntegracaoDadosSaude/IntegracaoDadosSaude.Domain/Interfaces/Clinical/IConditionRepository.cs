using IntegracaoDadosSaude.Domain.Entities.Clinical;

namespace IntegracaoDadosSaude.Domain.Interfaces.Clinical
{
    public interface IConditionRepository
    {
        Task<IEnumerable<Condition>> GetByPatientIdAsync(Guid patientId);

        Task<Condition?> GetByIdAsync(Guid id);

        Task AddAsync(Condition condition);

        Task UpdateAsync(Condition condition);
    }
}
