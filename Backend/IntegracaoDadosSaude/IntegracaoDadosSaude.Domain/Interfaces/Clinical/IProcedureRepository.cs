using IntegracaoDadosSaude.Domain.Entities.Clinical;

namespace IntegracaoDadosSaude.Domain.Interfaces.Clinical
{
    public interface IProcedureRepository
    {
        Task<IEnumerable<Procedure>> GetByPatientIdAsync(Guid patientId);

        Task<Procedure?> GetByIdAsync(Guid id);

        Task AddAsync(Procedure procedure);

        Task UpdateAsync(Procedure procedure);
    }
}
