
using IntegracaoDadosSaude.Application.DTOs.Patient;
using IntegracaoDadosSaude.Application.Interfaces;
using IntegracaoDadosSaude.Domain.Entities;
using IntegracaoDadosSaude.Domain.Interfaces;
using IntegracaoDadosSaude.Domain.Interfaces.Repositories;

namespace IntegracaoDadosSaude.Application.Services
{
    public class PatientService : IPatientService
    {
        private readonly IPatientRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public PatientService(
            IPatientRepository repository,
            IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<PatientDto>> GetAllAsync()
        {
            var patients = await _repository.GetAllWithDetailsAsync();

            return patients.Select(ToDto).ToList();
        }

        public async Task<PatientDto?> GetByIdAsync(Guid id)
        {
            var patient = await _repository.GetByIdWithDetailsAsync(id);

            return patient is null ? null : ToDto(patient);
        }

        public async Task<PatientDto?> GetByIdentifierAsync(string system, string value)
        {
            var candidates =
                await _repository.FindByIdentifierCandidatesAsync(
                    system, value);

            if (candidates.Count == 0)
                return null;

            if (candidates.Count > 1)
                throw new InvalidOperationException(
                    "Mais de um paciente possui esse identificador.");

            return ToDto(candidates[0]);
        }

        public async Task<PatientDto> CreateAsync(CreatePatientDto dto)
        {
            ValidateResourceType(dto);

            var patient = new Patient
            {
                Id = Guid.NewGuid(),
                Gender = dto.Gender,
                BirthDate = dto.BirthDate,
                Active = dto.Active
            };

            patient.Name = MapNames(dto.Name, patient.Id);

            patient.Identifier =
                MapIdentifiers(dto.Identifier, patient.Id);

            await _repository.AddAsync(patient);

            await _unitOfWork.SaveChangesAsync();

            return ToDto(patient);
        }

        public async Task<bool> UpdateAsync(Guid id, UpdatePatientDto dto)
        {
            ValidateResourceType(dto);

            if (dto.Id is not null &&
                (!Guid.TryParse(dto.Id, out var bodyId) ||
                 bodyId != id))
            {
                throw new ArgumentException(
                    "O ID informado no corpo não corresponde ao paciente.");
            }

            var patient = await _repository.GetByIdWithDetailsAsync(id);

            if (patient is null)
                return false;

            var names = MapNames(dto.Name, id);

            var identifiers = MapIdentifiers(dto.Identifier, id);

            patient.Gender = dto.Gender;
            patient.BirthDate = dto.BirthDate;
            patient.Active = dto.Active;

            _repository.ReplaceDetails(patient, names, identifiers);

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeactivateAsync(Guid id)
        {
            var patient = await _repository.GetByIdAsync(id);

            if (patient is null)
                return false;

            patient.Active = false;

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        private static void ValidateResourceType(CreatePatientDto dto)
        {
            if (dto.ResourceType != "Patient")
                throw new ArgumentException(
                    "O resourceType deve ser Patient.");
        }

        private static List<PatientName> MapNames(List<HumanNameDto> names, Guid patientId)
        {
            return (names ?? new()).Select(n => new PatientName
            {
                Id = Guid.NewGuid(),
                PatientId = patientId,
                Use = n.Use,
                Text = n.Text,
                Family = n.Family,
                Given = n.Given?.ToList() ?? new(),
                Prefix = n.Prefix?.ToList() ?? new(),
                Suffix = n.Suffix?.ToList() ?? new()
            }).ToList();
        }

        private static List<PatientIdentifier> MapIdentifiers(List<IdentifierDto> identifiers, Guid patientId)
        {
            return (identifiers ?? new()).Select(i =>
            {
                if (string.IsNullOrWhiteSpace(i.System) ||
                    string.IsNullOrWhiteSpace(i.Value))
                {
                    throw new ArgumentException(
                        "Identificadores devem possuir system e value.");
                }

                return new PatientIdentifier
                {
                    Id = Guid.NewGuid(),
                    PatientId = patientId,
                    System = i.System,
                    Value = i.Value
                };
            }).ToList();
        }

        private static PatientDto ToDto(Patient patient)
        {
            return new PatientDto
            {
                ResourceType = "Patient",
                Id = patient.Id.ToString(),
                Active = patient.Active,
                Gender = patient.Gender,
                BirthDate = patient.BirthDate,

                Name = patient.Name.Select(n => new HumanNameDto
                {
                    Use = n.Use,
                    Text = n.Text,
                    Family = n.Family,
                    Given = n.Given.ToList(),
                    Prefix = n.Prefix.ToList(),
                    Suffix = n.Suffix.ToList()
                }).ToList(),

                Identifier = patient.Identifier
                    .Select(i => new IdentifierDto
                    {
                        System = i.System,
                        Value = i.Value
                    }).ToList()
            };
        }
    }
}
