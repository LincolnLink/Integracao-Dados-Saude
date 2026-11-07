using IntegracaoDadosSaude.Domain.Entities.Clinical;

namespace IntegracaoDadosSaude.Domain.Interfaces.Repositories.Clinical
{
    public interface IAllergyIntoleranceRepository : IGenericRepository<AllergyIntolerance>
    {
        Task<IEnumerable<AllergyIntolerance>> GetByPatientIdAsync(Guid patientId);
    }
}
