using IntegracaoDadosSaude.Application.DTOs.Practitioner;

namespace IntegracaoDadosSaude.Application.Interfaces
{
    internal interface IPractitionerRepository
    {
        Task<IEnumerable<PractitionerDto>> GetAllAsync();

        Task<PractitionerDto?> GetByIdAsync(Guid id);

        Task<IEnumerable<PractitionerDto>> GetByOrganizationIdAsync(Guid organizationId);

        Task<PractitionerDto> CreateAsync(CreatePractitionerDto dto);

        Task<bool> UpdateAsync(Guid id, UpdatePractitionerDto dto);
    }
}
