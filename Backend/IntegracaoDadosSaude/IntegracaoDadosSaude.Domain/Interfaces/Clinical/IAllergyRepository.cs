using IntegracaoDadosSaude.Domain.Entities.Clinical;

namespace IntegracaoDadosSaude.Domain.Interfaces.Clinical
{
    public interface IAllergyRepository
    {
        Task<IEnumerable<Allergy>> GetByPatientIdAsync(Guid patientId);

        Task<Allergy?> GetByIdAsync(Guid id);

        Task AddAsync(Allergy allergy);

        Task UpdateAsync(Allergy allergy);
    }
}
