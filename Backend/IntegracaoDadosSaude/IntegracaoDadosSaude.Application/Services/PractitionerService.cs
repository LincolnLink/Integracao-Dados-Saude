
using IntegracaoDadosSaude.Application.DTOs.Practitioner;
using IntegracaoDadosSaude.Application.Interfaces;
using IntegracaoDadosSaude.Domain.Entities;
using IntegracaoDadosSaude.Domain.Interfaces;
using IntegracaoDadosSaude.Domain.Interfaces.Repositories;

namespace IntegracaoDadosSaude.Application.Services
{
    public class PractitionerService : IPractitionerService
    {
        private readonly IPractitionerRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public PractitionerService(
            IPractitionerRepository repository,
            IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<PractitionerDto>> GetAllAsync()
        {
            var practitioners =
                await _repository.GetAllWithDetailsAsync();

            return practitioners.Select(ToDto).ToList();
        }

        public async Task<PractitionerDto?> GetByIdAsync(Guid id)
        {
            var practitioner =
                await _repository.GetByIdWithDetailsAsync(id);

            return practitioner is null ? null : ToDto(practitioner);
        }

        public async Task<PractitionerDto?> GetByIdentifierAsync(
            string system, string value)
        {
            var practitioner =
                await _repository.GetByIdentifierAsync(system, value);

            return practitioner is null ? null : ToDto(practitioner);
        }

        public async Task<PractitionerDto> CreateAsync(CreatePractitionerDto dto) =>
            await SaveNewAsync(dto, null) ?? throw new InvalidOperationException();

        public async Task<bool> ImportAsync(Guid id, CreatePractitionerDto dto) =>
            await SaveNewAsync(dto, id) is not null;

        // Somente a importação pode fornecer o ID. A API continua gerando um novo.
        private async Task<PractitionerDto?> SaveNewAsync(CreatePractitionerDto dto, Guid? sourceId)
        {
            if (sourceId == Guid.Empty) throw new ArgumentException("ID de origem vazio.");
            var id = sourceId ?? Guid.NewGuid();
            ValidateResourceType(dto);

            await ValidateIdentifiersAsync(dto.Identifier, sourceId);

            var practitioner = new Practitioner
            {
                Id = id,
                Active = dto.Active,
                Gender = dto.Gender,
                Name = MapNames(dto.Name, id),
                Identifier = MapIdentifiers(dto.Identifier, id),
                Telecom = MapTelecom(dto.Telecom, id),
                Address = MapAddresses(dto.Address, id)
            };

            if (sourceId.HasValue && await GetByIdAsync(id) is { } existing)
            {
                ImportComparison.EnsureSame(existing, ToDto(practitioner));
                return null;
            }

            await _repository.AddAsync(practitioner);
            await _unitOfWork.SaveChangesAsync();

            return ToDto(practitioner);
        }

        public async Task<bool> UpdateAsync(
            Guid id, UpdatePractitionerDto dto)
        {
            ValidateResourceType(dto);

            if (dto.Id is not null &&
                (!Guid.TryParse(dto.Id, out var bodyId) ||
                 bodyId != id))
            {
                throw new ArgumentException(
                    "O ID do corpo não corresponde ao profissional.");
            }

            var practitioner =
                await _repository.GetByIdWithDetailsAsync(id);

            if (practitioner is null)
                return false;

            await ValidateIdentifiersAsync(dto.Identifier, id);

            var names = MapNames(dto.Name, id);
            var identifiers = MapIdentifiers(dto.Identifier, id);
            var telecom = MapTelecom(dto.Telecom, id);
            var addresses = MapAddresses(dto.Address, id);

            practitioner.Active = dto.Active;
            practitioner.Gender = dto.Gender;

            _repository.ReplaceDetails(
                practitioner,
                names,
                identifiers,
                telecom,
                addresses);

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeactivateAsync(Guid id)
        {
            var practitioner = await _repository.GetByIdAsync(id);

            if (practitioner is null)
                return false;

            practitioner.Active = false;

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        private static void ValidateResourceType(
            CreatePractitionerDto dto)
        {
            if (dto.ResourceType != "Practitioner")
                throw new ArgumentException(
                    "O resourceType deve ser Practitioner.");
        }

        private async Task ValidateIdentifiersAsync(
            IEnumerable<PractitionerIdentifierDto>? identifiers,
            Guid? currentId = null)
        {
            var seen = new HashSet<(string, string)>();

            foreach (var item in identifiers ??
                Enumerable.Empty<PractitionerIdentifierDto>())
            {
                if (string.IsNullOrWhiteSpace(item.System) ||
                    string.IsNullOrWhiteSpace(item.Value))
                {
                    throw new ArgumentException(
                        "O identificador deve possuir system e value.");
                }

                if (!seen.Add((item.System, item.Value)))
                {
                    throw new ArgumentException(
                        "Identificador repetido no cadastro.");
                }

                var existing = await _repository
                    .GetByIdentifierAsync(item.System, item.Value);

                if (existing is not null &&
                    existing.Id != currentId)
                {
                    throw new InvalidOperationException(
                        "Esse identificador já pertence a outro profissional.");
                }
            }
        }

        private static List<PractitionerName> MapNames(
            IEnumerable<PractitionerNameDto>? items,
            Guid practitionerId)
        {
            return (items ?? Enumerable.Empty<PractitionerNameDto>())
                .Select(n => new PractitionerName
                {
                    Id = Guid.NewGuid(),
                    PractitionerId = practitionerId,
                    Use = n.Use,
                    Text = n.Text,
                    Family = n.Family,
                    Given = n.Given?.ToList() ?? new(),
                    Prefix = n.Prefix?.ToList() ?? new(),
                    Suffix = n.Suffix?.ToList() ?? new()
                }).ToList();
        }

        private static List<PractitionerIdentifier> MapIdentifiers(
            IEnumerable<PractitionerIdentifierDto>? items,
            Guid practitionerId)
        {
            return (items ?? Enumerable.Empty<PractitionerIdentifierDto>())
                .Select(i => new PractitionerIdentifier
                {
                    Id = Guid.NewGuid(),
                    PractitionerId = practitionerId,
                    System = i.System!,
                    Value = i.Value!
                }).ToList();
        }

        private static List<PractitionerTelecom> MapTelecom(
            IEnumerable<PractitionerTelecomDto>? items,
            Guid practitionerId)
        {
            return (items ?? Enumerable.Empty<PractitionerTelecomDto>())
                .Select(t => new PractitionerTelecom
                {
                    Id = Guid.NewGuid(),
                    PractitionerId = practitionerId,
                    System = t.System,
                    Value = t.Value,
                    Use = t.Use
                }).ToList();
        }

        private static List<PractitionerAddress> MapAddresses(
            IEnumerable<PractitionerAddressDto>? items,
            Guid practitionerId)
        {
            return (items ?? Enumerable.Empty<PractitionerAddressDto>())
                .Select(a => new PractitionerAddress
                {
                    Id = Guid.NewGuid(),
                    PractitionerId = practitionerId,
                    Line = a.Line?.ToList() ?? new(),
                    City = a.City,
                    State = a.State,
                    PostalCode = a.PostalCode,
                    Country = a.Country
                }).ToList();
        }

        private static PractitionerDto ToDto(Practitioner p)
        {
            return new PractitionerDto
            {
                ResourceType = "Practitioner",
                Id = p.Id.ToString(),
                Active = p.Active,
                Gender = p.Gender,

                Name = p.Name.Select(n => new PractitionerNameDto
                {
                    Use = n.Use,
                    Text = n.Text,
                    Family = n.Family,
                    Given = n.Given.ToList(),
                    Prefix = n.Prefix.ToList(),
                    Suffix = n.Suffix.ToList()
                }).ToList(),

                Identifier = p.Identifier
                    .Select(i => new PractitionerIdentifierDto
                    {
                        System = i.System,
                        Value = i.Value
                    }).ToList(),

                Telecom = p.Telecom.Select(t =>
                    new PractitionerTelecomDto
                    {
                        System = t.System,
                        Value = t.Value,
                        Use = t.Use
                    }).ToList(),

                Address = p.Address.Select(a =>
                    new PractitionerAddressDto
                    {
                        Line = a.Line.ToList(),
                        City = a.City,
                        State = a.State,
                        PostalCode = a.PostalCode,
                        Country = a.Country
                    }).ToList()
            };
        }
    }
}
