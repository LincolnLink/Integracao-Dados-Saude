using IntegracaoDadosSaude.Application.DTOs.Clinical.Medication;

namespace IntegracaoDadosSaude.Application.Interfaces.Clinical
{
    public interface IMedicationRequestService
    {
        Task<IEnumerable<MedicationRequestDto>> GetAllAsync();

        Task<MedicationRequestDto?> GetByIdAsync(Guid id);

        Task<IEnumerable<MedicationRequestDto>> GetByPatientIdAsync(
            Guid patientId);

        Task<IEnumerable<MedicationRequestDto>> GetByEncounterIdAsync(
            Guid encounterId);

        Task<MedicationRequestDto> CreateAsync(
            CreateMedicationRequestDto dto);

        Task<bool> UpdateAsync(
            Guid id,
            UpdateMedicationRequestDto dto);

        Task<bool> ImportAsync(
            MedicationRequestDto dto,
            IReadOnlyDictionary<string, Guid> references);
    }
}