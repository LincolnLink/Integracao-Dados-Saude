using IntegracaoDadosSaude.Domain.Entities.Clinical;

namespace IntegracaoDadosSaude.Domain.Interfaces.Repositories.Clinical
{
    public interface IConditionRepository : IGenericRepository<Condition>
    {
        Task<IEnumerable<Condition>> GetByPatientIdAsync(Guid patientId);
    }
}
