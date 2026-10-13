using IntegracaoDadosSaude.Domain.Entities.Clinical;

namespace IntegracaoDadosSaude.Domain.Interfaces.Repositories.Clinical
{
    public interface IAllergyRepository : IGenericRepository<Allergy>
    {
        Task<IEnumerable<Allergy>> GetByPatientIdAsync(Guid patientId);
    }
}
