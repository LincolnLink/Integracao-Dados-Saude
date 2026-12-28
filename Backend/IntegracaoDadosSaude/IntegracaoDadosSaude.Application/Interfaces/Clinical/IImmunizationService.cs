using IntegracaoDadosSaude.Application.DTOs.Clinical.Immunization;

namespace IntegracaoDadosSaude.Application.Interfaces.Clinical
{
    public interface IImmunizationService
    {
        Task<bool> ImportAsync(Guid id, CreateImmunizationDto dto);

        Task<IEnumerable<ImmunizationDto>> GetAllAsync();

        Task<ImmunizationDto?> GetByIdAsync(Guid id);

        Task<IEnumerable<ImmunizationDto>> GetByPatientIdAsync(
            Guid patientId);

        Task<IEnumerable<ImmunizationDto>> GetByEncounterIdAsync(
            Guid encounterId);

        Task<ImmunizationDto> CreateAsync(
            CreateImmunizationDto dto);

        Task<bool> UpdateAsync(
            Guid id,
            UpdateImmunizationDto dto);
    }
}