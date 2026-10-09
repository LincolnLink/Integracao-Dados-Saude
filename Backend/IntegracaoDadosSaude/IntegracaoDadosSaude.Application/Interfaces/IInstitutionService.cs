using IntegracaoDadosSaude.Application.DTOs.Institution;

namespace IntegracaoDadosSaude.Application.Interfaces
{
    public interface IInstitutionService
    {
        Task<IEnumerable<InstitutionDto>> GetAllAsync();

        Task<InstitutionDto?> GetByIdAsync(Guid id);

        Task<InstitutionDto> CreateAsync(CreateInstitutionDto dto);

        Task<bool> UpdateAsync(Guid id, UpdateInstitutionDto dto);
    }
}
