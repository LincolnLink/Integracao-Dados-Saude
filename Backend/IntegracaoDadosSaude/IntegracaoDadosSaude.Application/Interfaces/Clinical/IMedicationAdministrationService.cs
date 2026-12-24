using IntegracaoDadosSaude.Application.DTOs.Clinical.Medication;

namespace IntegracaoDadosSaude.Application.Interfaces.Clinical
{
    public interface IMedicationAdministrationService
    {
        Task<IEnumerable<MedicationAdministrationDto>> GetAllAsync();

        Task<MedicationAdministrationDto?> GetByIdAsync(Guid id);

        Task<IEnumerable<MedicationAdministrationDto>> GetByPatientIdAsync(
            Guid patientId);

        Task<IEnumerable<MedicationAdministrationDto>> GetByEncounterIdAsync(
            Guid encounterId);

        Task<MedicationAdministrationDto> CreateAsync(
            CreateMedicationAdministrationDto dto);

        Task<bool> UpdateAsync(
            Guid id,
            UpdateMedicationAdministrationDto dto);

        Task<bool> ImportAsync(
            MedicationAdministrationDto dto,
            IReadOnlyDictionary<string, Guid> references);
    }
}