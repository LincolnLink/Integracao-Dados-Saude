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
        private readonly IOrganizationRepository _organizationRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IValidator<CreateOrganizationDto> _createValidator;
        private readonly IValidator<UpdateOrganizationDto> _updateValidator;
        private readonly ILogger<OrganizationService> _logger;

        public OrganizationService(
            IOrganizationRepository organizationRepository,
            IUnitOfWork unitOfWork,
            IValidator<CreateOrganizationDto> createValidator,
            IValidator<UpdateOrganizationDto> updateValidator,
            ILogger<OrganizationService> logger)
        {
            _organizationRepository = organizationRepository;
            _unitOfWork = unitOfWork;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
            _logger = logger;
        }

        public async Task<IEnumerable<OrganizationDto>> GetAllAsync()
        {
            var organizations = await _organizationRepository
                .GetAllWithIdentifiersAsync();

            return organizations.Select(ToDto).ToList();
        }

        public async Task<OrganizationDto?> GetByIdAsync(Guid id)
        {
            var organization = await _organizationRepository
                .GetByIdWithIdentifiersAsync(id);

            return organization is null ? null : ToDto(organization);
        }

        public async Task<OrganizationDto> CreateAsync(
            CreateOrganizationDto dto)
        {
            await _createValidator.ValidateAndThrowAsync(dto);

            await ValidateUniqueIdentifiersAsync(dto.Identifier);

            var organization = new Organization
            {
                Id = Guid.NewGuid(),
                Name = dto.Name.Trim(),
                Active = dto.Active,
                CreatedAt = DateTime.UtcNow,

                Identifier = dto.Identifier.Select(i =>
                    new OrganizationIdentifier
                    {
                        Id = Guid.NewGuid(),
                        System = i.System.Trim(),
                        Value = i.Value.Trim()
                    }).ToList()
            };

            await _organizationRepository.AddAsync(organization);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation(
                "Organização {OrganizationId} cadastrada com sucesso.",
                organization.Id);

            return ToDto(organization);
        }

        public async Task<bool> UpdateAsync(
            Guid id, UpdateOrganizationDto dto)
        {
            await _updateValidator.ValidateAndThrowAsync(dto);

            if (Guid.Parse(dto.Id) != id)
            {
                throw new ValidationException(
                    new[]
                    {
                        new ValidationFailure(
                            "Id",
                            "O id do JSON deve corresponder ao id da URL.")
                    });
            }

            var organization = await _organizationRepository
                .GetByIdWithIdentifiersAsync(id);

            if (organization is null)
                return false;

            await ValidateUniqueIdentifiersAsync(
                dto.Identifier, organization.Id);

            var requestedIdentifiers = dto.Identifier
                .Select(i => (
                    System: i.System.Trim(),
                    Value: i.Value.Trim()))
                .ToList();

            // Remove identificadores que não estão mais no DTO.
            foreach (var identifier in organization.Identifier.ToList())
            {
                bool exists = requestedIdentifiers.Any(i =>
                    i.System == identifier.System &&
                    i.Value == identifier.Value);

                if (!exists)
                    organization.Identifier.Remove(identifier);
            }

            // Adiciona somente os identificadores novos.
            foreach (var identifier in requestedIdentifiers)
            {
                bool exists = organization.Identifier.Any(i =>
                    i.System == identifier.System &&
                    i.Value == identifier.Value);

                if (!exists)
                {
                    organization.Identifier.Add(
                        new OrganizationIdentifier
                        {
                            Id = Guid.NewGuid(),
                            OrganizationId = organization.Id,
                            System = identifier.System,
                            Value = identifier.Value
                        });
                }
            }

            organization.Name = dto.Name.Trim();
            organization.Active = dto.Active;

            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation(
                "Organização {OrganizationId} atualizada. Ativa: {Active}",
                organization.Id,
                organization.Active);

            return true;
        }

        private async Task ValidateUniqueIdentifiersAsync(
            IEnumerable<IdentifierDto> identifiers,
            Guid? currentOrganizationId = null)
        {
            var keys = identifiers
                .Select(i => (
                    System: i.System.Trim(),
                    Value: i.Value.Trim()))
                .ToList();

            if (keys.Distinct().Count() != keys.Count)
            {
                throw new ValidationException(
                    new[]
                    {
                        new ValidationFailure(
                            "Identifier",
                            "Existem identificadores repetidos no JSON.")
                    });
            }

            foreach (var identifier in keys)
            {
                var existing = await _organizationRepository
                    .GetByIdentifierAsync(
                        identifier.System,
                        identifier.Value);

                if (existing is not null &&
                    existing.Id != currentOrganizationId)
                {
                    throw new ConflictException(
                        "Já existe outra organização cadastrada com esse identificador.");
                }
            }
        }

        private static OrganizationDto ToDto(Organization organization)
        {
            return new OrganizationDto
            {
                ResourceType = "Organization",
                Id = organization.Id.ToString(),
                Name = organization.Name,
                Active = organization.Active,

                Identifier = organization.Identifier
                    .Select(i => new IdentifierDto
                    {
                        System = i.System,
                        Value = i.Value
                    })
                    .ToList()
            };
        }
    }
}
