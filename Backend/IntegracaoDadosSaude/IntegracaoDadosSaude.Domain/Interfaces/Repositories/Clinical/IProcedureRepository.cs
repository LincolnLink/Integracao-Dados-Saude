
using IntegracaoDadosSaude.Domain.Entities.Clinical;

namespace IntegracaoDadosSaude.Domain.Interfaces.Repositories.Clinical
{
    public interface IProcedureRepository : IGenericRepository<Procedure>
    {
        Task<IEnumerable<Procedure>> GetByPatientIdAsync(Guid patientId);
    }
}
