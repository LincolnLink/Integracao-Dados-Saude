
using IntegracaoDadosSaude.Application.DTOs.Clinical.Allergy;

namespace IntegracaoDadosSaude.Application.Interfaces.Clinical
{
    public interface IAllergyService
    {
        Task<bool> ImportAsync(Guid id, CreateAllergyIntoleranceDto dto);

        Task<IEnumerable<AllergyIntoleranceDto>> GetAllAsync();

        Task<IEnumerable<AllergyIntoleranceDto>> GetByPatientIdAsync(
            Guid patientId);

        Task<AllergyIntoleranceDto?> GetByIdAsync(Guid id);

        Task<AllergyIntoleranceDto> CreateAsync(
            CreateAllergyIntoleranceDto dto);

        Task<bool> UpdateAsync(Guid id, UpdateAllergyDto dto);
    }
}
