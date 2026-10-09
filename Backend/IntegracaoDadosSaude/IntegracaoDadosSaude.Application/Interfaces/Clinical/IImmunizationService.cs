using IntegracaoDadosSaude.Application.DTOs.Clinical.Immunization;

namespace IntegracaoDadosSaude.Application.Interfaces.Clinical
{
    public interface IImmunizationService
    {
        Task<IEnumerable<ImmunizationDto>> GetByPatientIdAsync(Guid patientId);

        Task<ImmunizationDto?> GetByIdAsync(Guid id);

        Task<ImmunizationDto> CreateAsync(CreateImmunizationDto dto);

        Task<bool> UpdateAsync(Guid id, UpdateImmunizationDto dto);
    }
}
