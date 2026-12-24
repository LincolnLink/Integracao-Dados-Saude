using IntegracaoDadosSaude.Domain.Entities.Clinical;

namespace IntegracaoDadosSaude.Domain.Interfaces.Repositories.Clinical
{
    public interface IProcedureRepository : IGenericRepository<Procedure>
    {
        Task<IEnumerable<Procedure>> GetAllWithDetailsAsync();

        Task<Procedure?> GetByIdWithDetailsAsync(Guid id);

        Task<IEnumerable<Procedure>> GetByPatientIdAsync(Guid patientId);

        Task<IEnumerable<Procedure>> GetByEncounterIdAsync(Guid encounterId);

        Task<Procedure?> GetByIdForUpdateAsync(Guid id);

        Task<List<Condition>> GetReasonConditionsAsync(
            Guid patientId,
            IEnumerable<Guid> conditionIds);
    }
}