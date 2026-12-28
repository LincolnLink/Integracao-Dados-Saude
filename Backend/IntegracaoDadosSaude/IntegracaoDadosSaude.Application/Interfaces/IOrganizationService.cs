
using IntegracaoDadosSaude.Application.DTOs.Organization;

namespace IntegracaoDadosSaude.Application.Interfaces
{
    public interface IOrganizationService
    {
        Task<bool> ImportAsync(Guid id, CreateOrganizationDto dto);

        Task<IEnumerable<OrganizationDto>> GetAllAsync();

        Task<OrganizationDto?> GetByIdAsync(Guid id);

        Task<OrganizationDto?> GetByIdentifierAsync(
            string system, string value);

        Task<OrganizationDto> CreateAsync(CreateOrganizationDto dto);

        Task<bool> UpdateAsync(Guid id, UpdateOrganizationDto dto);

        Task<bool> DeactivateAsync(Guid id);
    }
}
