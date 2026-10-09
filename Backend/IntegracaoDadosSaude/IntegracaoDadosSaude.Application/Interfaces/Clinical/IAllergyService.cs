using IntegracaoDadosSaude.Application.DTOs.Clinical.Allergy;

namespace IntegracaoDadosSaude.Application.Interfaces.Clinical
{
    public interface IAllergyService
    {
        Task<IEnumerable<AllergyDto>> GetByPatientIdAsync(Guid patientId);

        Task<AllergyDto?> GetByIdAsync(Guid id);

        Task<AllergyDto> CreateAsync(CreateAllergyDto dto);

        Task<bool> UpdateAsync(Guid id, UpdateAllergyDto dto);
    }
}
