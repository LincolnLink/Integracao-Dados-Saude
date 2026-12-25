using IntegracaoDadosSaude.Application.DTOs.Auditing;
using IntegracaoDadosSaude.Domain.Filters;

namespace IntegracaoDadosSaude.Application.Interfaces.Auditing
{
    public interface IAuditEventService
    {
        Task<Guid> RegisterAsync(
            CreateAuditEventDto dto);

        Task<AuditEventDto?> GetByIdAsync(
            Guid id);

        Task<IEnumerable<AuditEventDto>> GetByRequestIdAsync(
            string requestId);

        Task<AuditEventPagedResultDto> SearchAsync(
            AuditEventFilter filter);
    }
}