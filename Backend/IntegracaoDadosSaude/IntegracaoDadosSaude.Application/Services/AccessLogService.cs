using IntegracaoDadosSaude.Application.DTOs.AccessLog;
using IntegracaoDadosSaude.Application.Interfaces;
using IntegracaoDadosSaude.Domain.Entities;
using IntegracaoDadosSaude.Domain.Filters;
using IntegracaoDadosSaude.Domain.Interfaces;
using IntegracaoDadosSaude.Domain.Interfaces.Repositories;

namespace IntegracaoDadosSaude.Application.Services
{
    public class AccessLogService : IAccessLogService
    {
        private readonly IAccessLogRepository _accessLogRepository;
        private readonly IUnitOfWork _unitOfWork;

        public AccessLogService(
            IAccessLogRepository accessLogRepository,
            IUnitOfWork unitOfWork)
        {
            _accessLogRepository = accessLogRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Guid> RegisterAsync(CreateAccessLogDto dto)
        {
            Validate(dto);

            var accessLog = new AccessLog
            {
                Id = Guid.NewGuid(),

                ActorUserId = dto.ActorUserId,
                ActorRole = dto.ActorRole,

                PatientId = dto.PatientId,
                PractitionerId = dto.PractitionerId,
                OrganizationId = dto.OrganizationId,

                Action = dto.Action.Trim(),
                ResourceType = dto.ResourceType.Trim(),
                ResourceId = dto.ResourceId,

                Outcome = dto.Outcome,
                OccurredAt = DateTimeOffset.UtcNow,

                RequestId = dto.RequestId
            };

            await _accessLogRepository.AddAsync(accessLog);

            await _unitOfWork.SaveChangesAsync();

            return accessLog.Id;
        }

        public async Task<AccessLogDto?> GetByIdAsync(Guid id)
        {
            var accessLog = await _accessLogRepository
                .GetByIdAsync(id);

            return accessLog is null
                ? null
                : MapToDto(accessLog);
        }

        public async Task<IEnumerable<AccessLogDto>>
            GetByRequestIdAsync(string requestId)
        {
            if (string.IsNullOrWhiteSpace(requestId))
            {
                throw new ArgumentException(
                    "O identificador da requisição é obrigatório.");
            }

            if (requestId.Length > 128)
            {
                throw new ArgumentException(
                    "O identificador da requisição deve possuir até 128 caracteres.");
            }

            var logs = await _accessLogRepository
                .GetByRequestIdAsync(requestId);

            return logs.Select(MapToDto).ToList();
        }

        public async Task<AccessLogPagedResultDto> SearchAsync(
            AccessLogFilter filter)
        {
            ArgumentNullException.ThrowIfNull(filter);

            var result = await _accessLogRepository
                .SearchAsync(filter);

            return new AccessLogPagedResultDto
            {
                Page = filter.Page,
                PageSize = filter.PageSize,
                TotalCount = result.TotalCount,

                Items = result.Items
                    .Select(MapToDto)
                    .ToList()
            };
        }

        private static void Validate(CreateAccessLogDto dto)
        {
            ArgumentNullException.ThrowIfNull(dto);

            if (string.IsNullOrWhiteSpace(dto.Action))
            {
                throw new ArgumentException(
                    "A ação é obrigatória.");
            }

            if (dto.Action.Length > 50)
            {
                throw new ArgumentException(
                    "A ação deve possuir até 50 caracteres.");
            }

            if (string.IsNullOrWhiteSpace(dto.ResourceType))
            {
                throw new ArgumentException(
                    "O tipo do recurso é obrigatório.");
            }

            if (dto.ResourceType.Length > 100)
            {
                throw new ArgumentException(
                    "O tipo do recurso deve possuir até 100 caracteres.");
            }

            if (dto.Outcome is not
                ("success" or "denied" or "error"))
            {
                throw new ArgumentException(
                    "Resultado da operação inválido.");
            }

            if (string.IsNullOrWhiteSpace(dto.RequestId))
            {
                throw new ArgumentException(
                    "O identificador da requisição é obrigatório.");
            }

            if (dto.RequestId.Length > 128)
            {
                throw new ArgumentException(
                    "O identificador da requisição deve possuir até 128 caracteres.");
            }

            if (dto.ActorRole?.Length > 50)
            {
                throw new ArgumentException(
                    "O perfil deve possuir até 50 caracteres.");
            }

            if (dto.ActorUserId == Guid.Empty ||
                dto.PatientId == Guid.Empty ||
                dto.PractitionerId == Guid.Empty ||
                dto.OrganizationId == Guid.Empty ||
                dto.ResourceId == Guid.Empty)
            {
                throw new ArgumentException(
                    "Os identificadores informados devem ser válidos.");
            }
        }

        private static AccessLogDto MapToDto(AccessLog accessLog)
        {
            return new AccessLogDto
            {
                Id = accessLog.Id,

                ActorUserId = accessLog.ActorUserId,
                ActorRole = accessLog.ActorRole,

                PatientId = accessLog.PatientId,
                PractitionerId = accessLog.PractitionerId,
                OrganizationId = accessLog.OrganizationId,

                Action = accessLog.Action,
                ResourceType = accessLog.ResourceType,
                ResourceId = accessLog.ResourceId,

                Outcome = accessLog.Outcome,
                OccurredAt = accessLog.OccurredAt,

                RequestId = accessLog.RequestId
            };
        }
    }
}