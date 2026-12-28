
using FluentValidation;
using FluentValidation.Results;
using IntegracaoDadosSaude.Application.DTOs.Organization;
using IntegracaoDadosSaude.Application.Exceptions;
using IntegracaoDadosSaude.Application.Interfaces;
using IntegracaoDadosSaude.Domain.Entities;
using IntegracaoDadosSaude.Domain.Interfaces;
using IntegracaoDadosSaude.Domain.Interfaces.Repositories;
using Microsoft.Extensions.Logging;

namespace IntegracaoDadosSaude.Application.Services
{
    public class OrganizationService : IOrganizationService
    {
        private readonly IOrganizationRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IValidator<CreateOrganizationDto> _createValidator;
        private readonly IValidator<UpdateOrganizationDto> _updateValidator;
        private readonly ILogger<OrganizationService> _logger;

        public OrganizationService(
            IOrganizationRepository repository,
            IUnitOfWork unitOfWork,
            IValidator<CreateOrganizationDto> createValidator,
            IValidator<UpdateOrganizationDto> updateValidator,
            ILogger<OrganizationService> logger)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
            _logger = logger;
        }

        public async Task<IEnumerable<OrganizationDto>> GetAllAsync()
        {
            var organizations = await _repository.GetAllWithDetailsAsync();
            return organizations.Select(ToDto).ToList();
        }

        public async Task<OrganizationDto?> GetByIdAsync(Guid id)
        {
            var organization = await _repository.GetByIdWithDetailsAsync(id);
            return organization is null ? null : ToDto(organization);
        }

        public async Task<OrganizationDto?> GetByIdentifierAsync(
            string system, string value)
        {
            var organization = await _repository.GetByIdentifierAsync(
                system, value);

            return organization is null ? null : ToDto(organization);
        }

        public async Task<OrganizationDto> CreateAsync(CreateOrganizationDto dto) =>
            await SaveNewAsync(dto, null) ?? throw new InvalidOperationException();

        public async Task<bool> ImportAsync(Guid id, CreateOrganizationDto dto) =>
            await SaveNewAsync(dto, id) is not null;

        // Somente a importação pode fornecer o ID. A API continua gerando um novo.
        private async Task<OrganizationDto?> SaveNewAsync(CreateOrganizationDto dto, Guid? sourceId)
        {
            if (sourceId == Guid.Empty) throw new ArgumentException("ID de origem vazio.");
            var id = sourceId ?? Guid.NewGuid();
            await _createValidator.ValidateAndThrowAsync(dto);
            await ValidateUniqueIdentifiersAsync(dto.Identifier, sourceId);

            var organization = new Organization
            {
                Id = id,
                Name = dto.Name.Trim(),
                Active = dto.Active,
                CreatedAt = DateTime.UtcNow,
                Identifier = MapIdentifiers(dto.Identifier, id),
                Address = MapAddresses(dto.Address, id),
                Telecom = MapTelecom(dto.Telecom, id),
                Type = MapTypes(dto.Type, id)
            };

            if (sourceId.HasValue && await GetByIdAsync(id) is { } existing)
            {
                ImportComparison.EnsureSame(existing, ToDto(organization));
                return null;
            }

            await _repository.AddAsync(organization);
            await _unitOfWork.SaveChangesAsync();

            if (!sourceId.HasValue)
                _logger.LogInformation("Organização {OrganizationId} cadastrada.", id);

            return ToDto(organization);
        }

        public async Task<bool> UpdateAsync(
            Guid id, UpdateOrganizationDto dto)
        {
            await _updateValidator.ValidateAndThrowAsync(dto);

            if (!Guid.TryParse(dto.Id, out var bodyId) ||
                bodyId != id)
            {
                throw new ValidationException(new[]
                {
                    new ValidationFailure(
                        "Id",
                        "O id do JSON deve corresponder ao id da URL.")
                });
            }

            var organization = await _repository.GetByIdWithDetailsAsync(id);

            if (organization is null)
                return false;

            await ValidateUniqueIdentifiersAsync(dto.Identifier, id);

            var identifiers = MapIdentifiers(dto.Identifier, id);
            var addresses = MapAddresses(dto.Address, id);
            var telecom = MapTelecom(dto.Telecom, id);
            var types = MapTypes(dto.Type, id);

            organization.Name = dto.Name.Trim();
            organization.Active = dto.Active;

            _repository.ReplaceDetails(
                organization,
                identifiers,
                addresses,
                telecom,
                types);

            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation(
                "Organização {OrganizationId} atualizada.", id);

            return true;
        }

        public async Task<bool> DeactivateAsync(Guid id)
        {
            var organization = await _repository.GetByIdAsync(id);

            if (organization is null)
                return false;

            organization.Active = false;
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        private async Task ValidateUniqueIdentifiersAsync(
            IEnumerable<IdentifierDto> identifiers,
            Guid? currentId = null)
        {
            var keys = identifiers.Select(i => (
                System: (i.System ?? "").Trim(),
                Value: (i.Value ?? "").Trim()
            )).ToList();

            if (keys.Any(i =>
                string.IsNullOrWhiteSpace(i.System) ||
                string.IsNullOrWhiteSpace(i.Value)))
            {
                throw new ValidationException(new[]
                {
                    new ValidationFailure(
                        "Identifier", "system e value são obrigatórios.")
                });
            }

            if (keys.Distinct().Count() != keys.Count)
            {
                throw new ValidationException(new[]
                {
                    new ValidationFailure(
                        "Identifier", "Identificadores repetidos no JSON.")
                });
            }

            foreach (var key in keys)
            {
                var existing = await _repository.GetByIdentifierAsync(
                    key.System, key.Value);

                if (existing is not null && existing.Id != currentId)
                {
                    throw new ConflictException(
                        "Identificador já pertence a outra organização.");
                }
            }
        }

        private static List<OrganizationIdentifier> MapIdentifiers(
            IEnumerable<IdentifierDto> items, Guid id)
        {
            return items.Select(i => new OrganizationIdentifier
            {
                Id = Guid.NewGuid(),
                OrganizationId = id,
                System = i.System.Trim(),
                Value = i.Value.Trim()
            }).ToList();
        }

        private static List<OrganizationAddress> MapAddresses(
            IEnumerable<OrganizationAddressDto>? items, Guid id)
        {
            return (items ?? Enumerable.Empty<OrganizationAddressDto>())
                .Select(a => new OrganizationAddress
                {
                    Id = Guid.NewGuid(),
                    OrganizationId = id,
                    Line = a.Line?.ToList() ?? new(),
                    City = a.City,
                    State = a.State,
                    PostalCode = a.PostalCode,
                    Country = a.Country
                }).ToList();
        }

        private static List<OrganizationTelecom> MapTelecom(
            IEnumerable<OrganizationTelecomDto>? items, Guid id)
        {
            return (items ?? Enumerable.Empty<OrganizationTelecomDto>())
                .Select(t => new OrganizationTelecom
                {
                    Id = Guid.NewGuid(),
                    OrganizationId = id,
                    System = t.System,
                    Value = t.Value,
                    Use = t.Use
                }).ToList();
        }

        private static List<OrganizationType> MapTypes(
            IEnumerable<OrganizationTypeDto>? items, Guid id)
        {
            var result = new List<OrganizationType>();

            foreach (var item in items ??
                Enumerable.Empty<OrganizationTypeDto>())
            {
                if (item.Coding?.Count > 1)
                {
                    throw new ValidationException(new[]
                    {
                        new ValidationFailure(
                            "Type",
                            "O protótipo aceita uma codificação por tipo.")
                    });
                }

                var coding = item.Coding?.FirstOrDefault();

                result.Add(new OrganizationType
                {
                    Id = Guid.NewGuid(),
                    OrganizationId = id,
                    System = coding?.System,
                    Code = coding?.Code,
                    Display = coding?.Display,
                    Text = item.Text
                });
            }

            return result;
        }

        private static OrganizationDto ToDto(Organization o)
        {
            return new OrganizationDto
            {
                ResourceType = "Organization",
                Id = o.Id.ToString(),
                Name = o.Name,
                Active = o.Active,

                Identifier = o.Identifier.Select(i => new IdentifierDto
                {
                    System = i.System,
                    Value = i.Value
                }).ToList(),

                Address = o.Address.Select(a => new OrganizationAddressDto
                {
                    Line = a.Line.ToList(),
                    City = a.City,
                    State = a.State,
                    PostalCode = a.PostalCode,
                    Country = a.Country
                }).ToList(),

                Telecom = o.Telecom.Select(t => new OrganizationTelecomDto
                {
                    System = t.System,
                    Value = t.Value,
                    Use = t.Use
                }).ToList(),

                Type = o.Type.Select(t => new OrganizationTypeDto
                {
                    Text = t.Text,
                    Coding = t.System is not null ||
                             t.Code is not null ||
                             t.Display is not null
                        ? new List<OrganizationCodingDto>
                        {
                            new OrganizationCodingDto
                            {
                                System = t.System,
                                Code = t.Code,
                                Display = t.Display
                            }
                        }
                        : new List<OrganizationCodingDto>()
                }).ToList()
            };
        }
    }
}
