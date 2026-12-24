using IntegracaoDadosSaude.Domain.Entities;
using IntegracaoDadosSaude.Domain.Filters;

namespace IntegracaoDadosSaude.Domain.Interfaces.Repositories
{
    public interface IAccessLogRepository : IGenericRepository<AccessLog>
    {
        Task<IEnumerable<AccessLog>> GetByPatientIdAsync(
            Guid patientId);

        Task<IEnumerable<AccessLog>> GetByPractitionerIdAsync(
            Guid practitionerId);

        Task<IEnumerable<AccessLog>> GetByRequestIdAsync(
            string requestId);

        Task<(List<AccessLog> Items, int TotalCount)> SearchAsync(
            AccessLogFilter filter);
    }
}