using IntegracaoDadosSaude.Application.DTOs.AccessLog;
using IntegracaoDadosSaude.Domain.Filters;

namespace IntegracaoDadosSaude.Application.Interfaces
{
    public interface IAccessLogService
    {
        Task<Guid> RegisterAsync(
            CreateAccessLogDto dto);

        Task<AccessLogDto?> GetByIdAsync(
            Guid id);

        Task<IEnumerable<AccessLogDto>> GetByRequestIdAsync(
            string requestId);

        Task<AccessLogPagedResultDto> SearchAsync(
            AccessLogFilter filter);
    }
}