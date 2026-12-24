
using IntegracaoDadosSaude.Domain.Entities.Clinical;
using IntegracaoDadosSaude.Domain.Interfaces.Repositories;

namespace IntegracaoDadosSaude.Domain.Interfaces.Repositories.Clinical
{
    public interface IAllergyIntoleranceRepository
        : IGenericRepository<AllergyIntolerance>
    {
        Task<List<AllergyIntolerance>> GetByPatientIdAsync(
            Guid patientId);
    }
}
