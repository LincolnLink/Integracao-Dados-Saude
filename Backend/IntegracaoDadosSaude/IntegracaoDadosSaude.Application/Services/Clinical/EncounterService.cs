
using IntegracaoDadosSaude.Application.DTOs.Encounter;
using IntegracaoDadosSaude.Application.Interfaces;
using IntegracaoDadosSaude.Domain.Entities;
using IntegracaoDadosSaude.Domain.Entities.Clinical;
using IntegracaoDadosSaude.Domain.Interfaces;
using IntegracaoDadosSaude.Domain.Interfaces.Repositories;
using IntegracaoDadosSaude.Domain.Interfaces.Repositories.Clinical;

namespace IntegracaoDadosSaude.Application.Services
{
    public class EncounterService : IEncounterService
    {
        private readonly IEncounterRepository _repository;
        private readonly IGenericRepository<Patient> _patients;
        private readonly IGenericRepository<Organization> _organizations;
        private readonly IGenericRepository<Practitioner> _practitioners;
        private readonly IGenericRepository<PractitionerRole> _roles;
        private readonly IUnitOfWork _unitOfWork;

        public EncounterService(
            IEncounterRepository repository,
            IUnitOfWork unitOfWork,
            IGenericRepository<Patient> patients,
            IGenericRepository<Organization> organizations,
            IGenericRepository<Practitioner> practitioners,
            IGenericRepository<PractitionerRole> roles)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _patients = patients;
            _organizations = organizations;
            _practitioners = practitioners;
            _roles = roles;
        }

        public async Task<IEnumerable<EncounterDto>> GetAllAsync()
        {
            var encounters = await _repository.GetAllWithDetailsAsync();
            return encounters.Select(ToDto).ToList();
        }

        public async Task<EncounterDto?> GetByIdAsync(Guid id)
        {
            var encounter = await _repository.GetByIdWithDetailsAsync(id);
            return encounter is null ? null : ToDto(encounter);
        }

        public async Task<IEnumerable<EncounterDto>> GetByPatientIdAsync(
            Guid patientId)
        {
            var encounters = await _repository.GetByPatientIdAsync(patientId);
            return encounters.Select(ToDto).ToList();
        }

        public async Task<EncounterDto> CreateAsync(CreateEncounterDto dto) =>
            await SaveNewAsync(dto, null) ?? throw new InvalidOperationException();

        public async Task<bool> ImportAsync(Guid id, CreateEncounterDto dto) =>
            await SaveNewAsync(dto, id) is not null;

        // Somente a importação pode fornecer o ID. A API continua gerando um novo.
        private async Task<EncounterDto?> SaveNewAsync(CreateEncounterDto dto, Guid? sourceId)
        {
            if (sourceId == Guid.Empty) throw new ArgumentException("ID de origem vazio.");
            var id = sourceId ?? Guid.NewGuid();
            ValidateDto(dto);

            var encounter = MapEncounter(dto, id);

            await ValidateReferencesAsync(encounter);

            if (sourceId.HasValue && await GetByIdAsync(id) is { } existing)
            {
                ImportComparison.EnsureSame(existing, ToDto(encounter));
                return null;
            }

            await _repository.AddAsync(encounter);
            await _unitOfWork.SaveChangesAsync();

            return ToDto(encounter);
        }

        public async Task<bool> UpdateAsync(
            Guid id, UpdateEncounterDto dto)
        {
            ValidateDto(dto);

            if (dto.Id is not null &&
                (!Guid.TryParse(dto.Id, out var bodyId) || bodyId != id))
            {
                throw new ArgumentException(
                    "O ID do JSON deve corresponder ao ID da URL.");
            }

            var existing = await _repository.GetByIdWithDetailsAsync(id);

            if (existing is null)
                return false;

            var updated = MapEncounter(dto, id);

            await ValidateReferencesAsync(updated);

            existing.PatientId = updated.PatientId;
            existing.OrganizationId = updated.OrganizationId;
            existing.Status = updated.Status;
            existing.ClassSystem = updated.ClassSystem;
            existing.ClassCode = updated.ClassCode;
            existing.ClassDisplay = updated.ClassDisplay;
            existing.PeriodStart = updated.PeriodStart;
            existing.PeriodEnd = updated.PeriodEnd;

            _repository.ReplaceDetails(
                existing,
                updated.Participants.ToList(),
                updated.Type.ToList(),
                updated.ReasonCode.ToList(),
                updated.Hospitalization);

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        private async Task ValidateReferencesAsync(Encounter encounter)
        {
            if (await _patients.GetByIdAsync(encounter.PatientId) is null)
                throw new ArgumentException(
                    "O paciente informado não existe.");

            if (encounter.OrganizationId is Guid organizationId &&
                await _organizations.GetByIdAsync(organizationId) is null)
                throw new ArgumentException(
                    "A organização informada não existe.");

            foreach (var participant in encounter.Participants)
            {
                if (participant.PractitionerId is Guid practitionerId &&
                    await _practitioners.GetByIdAsync(practitionerId) is null)
                    throw new ArgumentException(
                        "Um dos profissionais não existe.");

                if (participant.PractitionerRoleId is Guid roleId &&
                    await _roles.GetByIdAsync(roleId) is null)
                    throw new ArgumentException(
                        "Um dos vínculos profissionais não existe.");
            }
        }

        private static void ValidateDto(CreateEncounterDto dto)
        {
            if (dto.ResourceType != "Encounter")
                throw new ArgumentException(
                    "O resourceType deve ser Encounter.");

            if (string.IsNullOrWhiteSpace(dto.Status))
                throw new ArgumentException(
                    "O status é obrigatório.");

            if (dto.Class is null ||
                string.IsNullOrWhiteSpace(dto.Class.Code))
                throw new ArgumentException(
                    "O código da classe do atendimento é obrigatório.");

            ValidatePeriod(dto.Period);
        }

        private static void ValidatePeriod(EncounterPeriodDto? period)
        {
            if (period?.Start is not null &&
                period.End is not null &&
                period.End < period.Start)
                throw new ArgumentException(
                    "A data final não pode ser anterior à inicial.");
        }

        private static Guid ReadReference(
            string? reference, string resourceType)
        {
            var parts = (reference ?? "").Split('/');

            if (parts.Length != 2 ||
                parts[0] != resourceType ||
                !Guid.TryParse(parts[1], out var id))
                throw new ArgumentException(
                    $"Referência inválida. Use {resourceType}/GUID.");

            return id;
        }

        private static EncounterCodingDto? OnlyCoding(
            EncounterCodeableConceptDto concept)
        {
            if (concept.Coding?.Count > 1)
                throw new ArgumentException(
                    "O protótipo aceita uma codificação por conceito.");

            return concept.Coding?.FirstOrDefault();
        }

        private static Encounter MapEncounter(
            CreateEncounterDto dto, Guid id)
        {
            var patientId = ReadReference(
                dto.Subject?.Reference, "Patient");

            Guid? organizationId = null;

            if (!string.IsNullOrWhiteSpace(
                dto.ServiceProvider?.Reference))
            {
                organizationId = ReadReference(
                    dto.ServiceProvider.Reference, "Organization");
            }

            var encounter = new Encounter
            {
                Id = id,
                PatientId = patientId,
                OrganizationId = organizationId,
                Status = dto.Status,
                ClassSystem = dto.Class.System ?? "",
                ClassCode = dto.Class.Code ?? "",
                ClassDisplay = dto.Class.Display,
                PeriodStart = dto.Period?.Start,
                PeriodEnd = dto.Period?.End
            };

            foreach (var item in dto.Type ??
                new List<EncounterCodeableConceptDto>())
            {
                var coding = OnlyCoding(item);

                encounter.Type.Add(new EncounterType
                {
                    Id = Guid.NewGuid(),
                    EncounterId = id,
                    System = coding?.System,
                    Code = coding?.Code,
                    Display = coding?.Display,
                    Text = item.Text
                });
            }

            foreach (var item in dto.ReasonCode ??
                new List<EncounterCodeableConceptDto>())
            {
                var coding = OnlyCoding(item);

                encounter.ReasonCode.Add(new EncounterReasonCode
                {
                    Id = Guid.NewGuid(),
                    EncounterId = id,
                    System = coding?.System,
                    Code = coding?.Code,
                    Display = coding?.Display,
                    Text = item.Text
                });
            }

            foreach (var item in dto.Participant ??
                new List<EncounterParticipantDto>())
            {
                ValidatePeriod(item.Period);

                Guid? practitionerId = null;
                Guid? roleId = null;

                var reference = item.Individual?.Reference;

                if (!string.IsNullOrWhiteSpace(reference))
                {
                    if (reference.StartsWith("Practitioner/"))
                        practitionerId = ReadReference(
                            reference, "Practitioner");
                    else if (reference.StartsWith("PractitionerRole/"))
                        roleId = ReadReference(
                            reference, "PractitionerRole");
                    else
                        throw new ArgumentException(
                            "Participante deve referenciar " +
                            "Practitioner ou PractitionerRole.");
                }

                encounter.Participants.Add(new EncounterParticipant
                {
                    Id = Guid.NewGuid(),
                    EncounterId = id,
                    PractitionerId = practitionerId,
                    PractitionerRoleId = roleId,
                    PeriodStart = item.Period?.Start,
                    PeriodEnd = item.Period?.End
                });
            }

            if (dto.Hospitalization is not null)
            {
                var disposition =
                    dto.Hospitalization.DischargeDisposition;

                var coding = disposition is null
                    ? null
                    : OnlyCoding(disposition);

                encounter.Hospitalization = new EncounterHospitalization
                {
                    Id = Guid.NewGuid(),
                    EncounterId = id,
                    DischargeDispositionSystem = coding?.System,
                    DischargeDispositionCode = coding?.Code,
                    DischargeDispositionDisplay = coding?.Display,
                    DischargeDispositionText = disposition?.Text
                };
            }

            return encounter;
        }

        private static EncounterCodeableConceptDto ToConcept(
            string? system,
            string? code,
            string? display,
            string? text)
        {
            var result = new EncounterCodeableConceptDto
            {
                Text = text
            };

            if (system is not null ||
                code is not null ||
                display is not null)
            {
                result.Coding.Add(new EncounterCodingDto
                {
                    System = system,
                    Code = code,
                    Display = display
                });
            }

            return result;
        }

        private static EncounterDto ToDto(Encounter e)
        {
            return new EncounterDto
            {
                ResourceType = "Encounter",
                Id = e.Id.ToString(),
                Status = e.Status,

                Class = new EncounterCodingDto
                {
                    System = e.ClassSystem,
                    Code = e.ClassCode,
                    Display = e.ClassDisplay
                },

                Subject = new EncounterReferenceDto
                {
                    Reference = $"Patient/{e.PatientId}"
                },

                ServiceProvider = e.OrganizationId is Guid orgId
                    ? new EncounterReferenceDto
                    {
                        Reference = $"Organization/{orgId}"
                    }
                    : null,

                Period = new EncounterPeriodDto
                {
                    Start = e.PeriodStart,
                    End = e.PeriodEnd
                },

                Type = e.Type.Select(t => ToConcept(
                    t.System, t.Code, t.Display, t.Text)).ToList(),

                ReasonCode = e.ReasonCode.Select(r => ToConcept(
                    r.System, r.Code, r.Display, r.Text)).ToList(),

                Participant = e.Participants.Select(p =>
                    new EncounterParticipantDto
                    {
                        Individual = p.PractitionerId is Guid pid
                            ? new EncounterReferenceDto
                            {
                                Reference = $"Practitioner/{pid}"
                            }
                            : p.PractitionerRoleId is Guid rid
                                ? new EncounterReferenceDto
                                {
                                    Reference = $"PractitionerRole/{rid}"
                                }
                                : null,

                        Period = new EncounterPeriodDto
                        {
                            Start = p.PeriodStart,
                            End = p.PeriodEnd
                        }
                    }).ToList(),

                Hospitalization = e.Hospitalization is null
                    ? null
                    : new EncounterHospitalizationDto
                    {
                        DischargeDisposition = ToConcept(
                            e.Hospitalization.DischargeDispositionSystem,
                            e.Hospitalization.DischargeDispositionCode,
                            e.Hospitalization.DischargeDispositionDisplay,
                            e.Hospitalization.DischargeDispositionText)
                    }
            };
        }
    }
}
