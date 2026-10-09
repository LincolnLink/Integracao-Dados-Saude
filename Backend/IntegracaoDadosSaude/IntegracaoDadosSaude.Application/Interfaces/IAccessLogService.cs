using IntegracaoDadosSaude.Application.DTOs.AccessLog;

namespace IntegracaoDadosSaude.Application.Interfaces
{
    public interface IAccessLogService
    {
        Task<IEnumerable<AccessLogDto>> GetAllAsync();

        Task<IEnumerable<AccessLogDto>> GetByPatientIdAsync(Guid patientId);

        Task<AccessLogDto?> GetByIdAsync(Guid id);

        Task<AccessLogDto> CreateAsync(CreateAccessLogDto dto);
    }
}
