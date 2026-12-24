
using IntegracaoDadosSaude.Domain.Entities.Clinical;
using IntegracaoDadosSaude.Domain.Interfaces.Repositories;

namespace IntegracaoDadosSaude.Domain.Interfaces.Repositories.Clinical
{
    public interface IConditionRepository
        : IGenericRepository<Condition>
    {
        Task<List<Condition>> GetByPatientIdAsync(Guid patientId);

        Task<List<Condition>> GetByEncounterIdAsync(Guid encounterId);
    }
}
