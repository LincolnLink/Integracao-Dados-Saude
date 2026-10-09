using IntegracaoDadosSaude.Application.DTOs.Clinical.Medication;

namespace IntegracaoDadosSaude.Application.Interfaces.Clinical
{
    public interface IMedicationService
    {
        Task<IEnumerable<MedicationDto>> GetByPatientIdAsync(Guid patientId);

        Task<MedicationDto?> GetByIdAsync(Guid id);

        Task<MedicationDto> CreateAsync(CreateMedicationDto dto);

        Task<bool> UpdateAsync(Guid id, UpdateMedicationDto dto);
    }
}
