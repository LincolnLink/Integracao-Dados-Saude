using IntegracaoDadosSaude.Application.DTOs.Professional;

namespace IntegracaoDadosSaude.Application.Interfaces
{
    internal interface IProfessionalService
    {
        Task<IEnumerable<ProfessionalDto>> GetAllAsync();

        Task<ProfessionalDto?> GetByIdAsync(Guid id);

        Task<IEnumerable<ProfessionalDto>> GetByOrganizationIdAsync(Guid organizationId);

        Task<ProfessionalDto> CreateAsync(CreateProfessionalDto dto);

        Task<bool> UpdateAsync(Guid id, UpdateProfessionalDto dto);
    }
}
