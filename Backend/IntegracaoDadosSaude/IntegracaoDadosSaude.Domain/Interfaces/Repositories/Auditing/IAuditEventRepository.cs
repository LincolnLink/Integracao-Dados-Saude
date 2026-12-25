using IntegracaoDadosSaude.Domain.Entities.Auditing;
using IntegracaoDadosSaude.Domain.Filters;

namespace IntegracaoDadosSaude.Domain.Interfaces.Repositories.Auditing
{
    public interface IAuditEventRepository
        : IGenericRepository<AuditEvent>
    {
        Task<AuditEvent?> GetByIdWithDetailsAsync(Guid id);

        Task<List<AuditEvent>> GetByRequestIdAsync(
            string requestId);

        Task<(List<AuditEvent> Items, int TotalCount)> SearchAsync(
            AuditEventFilter filter);
    }
}