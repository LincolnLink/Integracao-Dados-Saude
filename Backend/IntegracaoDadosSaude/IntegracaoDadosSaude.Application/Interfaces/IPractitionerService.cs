
using IntegracaoDadosSaude.Application.DTOs.Practitioner;

namespace IntegracaoDadosSaude.Application.Interfaces
{
    public interface IPractitionerService
    {
        Task<bool> ImportAsync(Guid id, CreatePractitionerDto dto);

        Task<IEnumerable<PractitionerDto>> GetAllAsync();

        Task<PractitionerDto?> GetByIdAsync(Guid id);

        Task<PractitionerDto?> GetByIdentifierAsync(
            string system, string value);

        Task<PractitionerDto> CreateAsync(
            CreatePractitionerDto dto);

        Task<bool> UpdateAsync(
            Guid id, UpdatePractitionerDto dto);

        Task<bool> DeactivateAsync(Guid id);
    }
}
