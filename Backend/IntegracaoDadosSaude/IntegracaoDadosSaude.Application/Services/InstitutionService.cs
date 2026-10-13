using IntegracaoDadosSaude.Application.DTOs.Institution;
using IntegracaoDadosSaude.Application.Interfaces;

namespace IntegracaoDadosSaude.Application.Services
{
    public class InstitutionService : IInstitutionService
    {
        public Task<InstitutionDto> CreateAsync(CreateInstitutionDto dto)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<InstitutionDto>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task<InstitutionDto?> GetByIdAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public Task<bool> UpdateAsync(Guid id, UpdateInstitutionDto dto)
        {
            throw new NotImplementedException();
        }
    }
}
