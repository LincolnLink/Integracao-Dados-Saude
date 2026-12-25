using IntegracaoDadosSaude.Application.DTOs.Auditing;
using IntegracaoDadosSaude.Application.Interfaces.Auditing;
using IntegracaoDadosSaude.Domain.Entities.Auditing;
using IntegracaoDadosSaude.Domain.Filters;
using IntegracaoDadosSaude.Domain.Interfaces;
using IntegracaoDadosSaude.Domain.Interfaces.Repositories.Auditing;

namespace IntegracaoDadosSaude.Application.Services.Auditing
{
    public class AuditEventService : IAuditEventService
    {
        private readonly IAuditEventRepository _auditEventRepository;
        private readonly IUnitOfWork _unitOfWork;

        public AuditEventService(
            IAuditEventRepository auditEventRepository,
            IUnitOfWork unitOfWork)
        {
            _auditEventRepository = auditEventRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Guid> RegisterAsync(CreateAuditEventDto dto)
        {
            Validate(dto);

            var auditEvent = new AuditEvent
            {
                Id = Guid.NewGuid(),

                TypeSystem = dto.Type.System,
                TypeCode = dto.Type.Code,
                TypeDisplay = dto.Type.Display,

                Action = dto.Action,
                Outcome = dto.Outcome,

                Recorded = DateTimeOffset.UtcNow,

                SourceObserverReference = dto.Source.Observer.Reference,
                SourceSite = dto.Source.Site,

                RequestId = dto.RequestId
            };

            foreach (var agent in dto.Agent)
            {
                var coding = agent.Type?.Coding?.FirstOrDefault();

                auditEvent.Agents.Add(new AuditEventAgent
                {
                    Id = Guid.NewGuid(),

                    AuditEventId = auditEvent.Id,

                    WhoReference = agent.Who?.Reference,
                    AltId = agent.AltId,
                    Name = agent.Name,

                    Requestor = agent.Requestor,

                    TypeSystem = coding?.System,
                    TypeCode = coding?.Code,
                    TypeDisplay = coding?.Display
                });
            }

            if (dto.Entity is not null)
            {
                foreach (var entity in dto.Entity)
                {
                    auditEvent.Entities.Add(new AuditEventEntity
                    {
                        Id = Guid.NewGuid(),

                        AuditEventId = auditEvent.Id,

                        WhatReference = entity.What?.Reference,
                        Name = entity.Name,
                        Description = entity.Description
                    });
                }
            }

            await _auditEventRepository.AddAsync(auditEvent);

            await _unitOfWork.SaveChangesAsync();

            return auditEvent.Id;
        }

        public async Task<AuditEventDto?> GetByIdAsync(Guid id)
        {
            var auditEvent = await _auditEventRepository
                .GetByIdWithDetailsAsync(id);

            return auditEvent is null
                ? null
                : MapToDto(auditEvent);
        }

        public async Task<IEnumerable<AuditEventDto>>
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

            var auditEvents = await _auditEventRepository
                .GetByRequestIdAsync(requestId);

            return auditEvents.Select(MapToDto).ToList();
        }

        public async Task<AuditEventPagedResultDto> SearchAsync(
            AuditEventFilter filter)
        {
            ArgumentNullException.ThrowIfNull(filter);

            var result = await _auditEventRepository
                .SearchAsync(filter);

            return new AuditEventPagedResultDto
            {
                Page = filter.Page,
                PageSize = filter.PageSize,
                TotalCount = result.TotalCount,

                Items = result.Items
                    .Select(MapToDto)
                    .ToList()
            };
        }

        private static void Validate(CreateAuditEventDto dto)
        {
            ArgumentNullException.ThrowIfNull(dto);

            if (dto.ResourceType != "AuditEvent")
            {
                throw new ArgumentException(
                    "O resourceType deve ser AuditEvent.");
            }

            if (dto.Type is null ||
                string.IsNullOrWhiteSpace(dto.Type.System) ||
                string.IsNullOrWhiteSpace(dto.Type.Code))
            {
                throw new ArgumentException(
                    "O tipo do evento deve possuir system e code.");
            }

            ValidateCoding(dto.Type);

            if (dto.Action is not null &&
                dto.Action is not ("C" or "R" or "U" or "D" or "E"))
            {
                throw new ArgumentException(
                    "Ação de auditoria inválida.");
            }

            if (dto.Outcome is not null &&
                dto.Outcome is not ("0" or "4" or "8" or "12"))
            {
                throw new ArgumentException(
                    "Resultado de auditoria inválido.");
            }

            if (dto.Source is null ||
                dto.Source.Observer is null ||
                string.IsNullOrWhiteSpace(dto.Source.Observer.Reference))
            {
                throw new ArgumentException(
                    "O source.observer é obrigatório.");
            }

            ValidateLength(
                dto.Source.Observer.Reference,
                500,
                "source.observer.reference");

            ValidateLength(
                dto.Source.Site,
                200,
                "source.site");

            if (string.IsNullOrWhiteSpace(dto.RequestId))
            {
                throw new ArgumentException(
                    "O identificador da requisição é obrigatório.");
            }

            ValidateLength(dto.RequestId, 128, "RequestId");

            if (dto.Agent is null || dto.Agent.Count == 0)
            {
                throw new ArgumentException(
                    "O evento deve possuir pelo menos um agente.");
            }

            if (dto.Agent.Any(a => a is null))
            {
                throw new ArgumentException(
                    "O agente informado é inválido.");
            }

            if (dto.Agent.Count(a => a.Requestor) > 1)
            {
                throw new ArgumentException(
                    "Somente um agente pode ser o solicitante da operação.");
            }

            foreach (var agent in dto.Agent)
            {
                if (agent.Who is not null &&
                    string.IsNullOrWhiteSpace(agent.Who.Reference))
                {
                    throw new ArgumentException(
                        "A referência do agente é inválida.");
                }

                ValidateLength(
                    agent.Who?.Reference,
                    500,
                    "agent.who.reference");

                ValidateLength(agent.AltId, 200, "agent.altId");

                ValidateLength(agent.Name, 200, "agent.name");

                if (agent.Type is not null)
                {
                    if (agent.Type.Coding is null ||
                        agent.Type.Coding.Count != 1)
                    {
                        throw new ArgumentException(
                            "O protótipo suporta uma codificação por tipo de agente.");
                    }

                    ValidateCoding(agent.Type.Coding[0]);
                }
            }

            if (dto.Entity is not null)
            {
                foreach (var entity in dto.Entity)
                {
                    if (entity is null)
                    {
                        throw new ArgumentException(
                            "A entidade informada é inválida.");
                    }

                    if (string.IsNullOrWhiteSpace(entity.What?.Reference) &&
                        string.IsNullOrWhiteSpace(entity.Name) &&
                        string.IsNullOrWhiteSpace(entity.Description))
                    {
                        throw new ArgumentException(
                            "Informe uma referência, nome ou descrição da entidade.");
                    }

                    if (entity.What is not null &&
                        string.IsNullOrWhiteSpace(entity.What.Reference))
                    {
                        throw new ArgumentException(
                            "A referência da entidade é inválida.");
                    }

                    ValidateLength(
                        entity.What?.Reference,
                        500,
                        "entity.what.reference");

                    ValidateLength(entity.Name, 200, "entity.name");

                    ValidateLength(
                        entity.Description,
                        1000,
                        "entity.description");
                }
            }
        }

        private static void ValidateCoding(AuditEventCodingDto coding)
        {
            if (coding is null ||
                string.IsNullOrWhiteSpace(coding.System) ||
                string.IsNullOrWhiteSpace(coding.Code))
            {
                throw new ArgumentException(
                    "A codificação deve possuir system e code.");
            }

            ValidateLength(coding.System, 300, "system");
            ValidateLength(coding.Code, 100, "code");
            ValidateLength(coding.Display, 200, "display");
        }

        private static void ValidateLength(
            string? value,
            int maximumLength,
            string fieldName)
        {
            if (value?.Length > maximumLength)
            {
                throw new ArgumentException(
                    $"O campo {fieldName} deve possuir até " +
                    $"{maximumLength} caracteres.");
            }
        }

        private static AuditEventDto MapToDto(AuditEvent auditEvent)
        {
            return new AuditEventDto
            {
                ResourceType = "AuditEvent",

                Id = auditEvent.Id.ToString(),

                Type = new AuditEventCodingDto
                {
                    System = auditEvent.TypeSystem,
                    Code = auditEvent.TypeCode,
                    Display = auditEvent.TypeDisplay
                },

                Action = auditEvent.Action,

                Recorded = auditEvent.Recorded,

                Outcome = auditEvent.Outcome,

                Agent = auditEvent.Agents
                    .Select(agent => new AuditEventAgentDto
                    {
                        Who = string.IsNullOrWhiteSpace(
                            agent.WhoReference)
                            ? null
                            : new AuditEventReferenceDto
                            {
                                Reference = agent.WhoReference
                            },

                        AltId = agent.AltId,
                        Name = agent.Name,
                        Requestor = agent.Requestor,

                        Type = agent.TypeSystem is not null &&
                               agent.TypeCode is not null
                            ? new AuditEventCodeableConceptDto
                            {
                                Coding = new List<AuditEventCodingDto>
                                {
                                    new AuditEventCodingDto
                                    {
                                        System = agent.TypeSystem,
                                        Code = agent.TypeCode,
                                        Display = agent.TypeDisplay
                                    }
                                }
                            }
                            : null
                    })
                    .ToList(),

                Source = new AuditEventSourceDto
                {
                    Site = auditEvent.SourceSite,

                    Observer = new AuditEventReferenceDto
                    {
                        Reference = auditEvent.SourceObserverReference
                    }
                },

                Entity = auditEvent.Entities.Any()
                    ? auditEvent.Entities
                        .Select(entity => new AuditEventEntityDto
                        {
                            What = string.IsNullOrWhiteSpace(
                                entity.WhatReference)
                                ? null
                                : new AuditEventReferenceDto
                                {
                                    Reference = entity.WhatReference
                                },

                            Name = entity.Name,
                            Description = entity.Description
                        })
                        .ToList()
                    : null
            };
        }
    }
}