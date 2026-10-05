using IntegracaoDadosSaude.Domain.Entities.Clinical;

namespace IntegracaoDadosSaude.Domain.Interfaces.Clinical
{
    public interface IImmunizationRepository
    {
        Task<IEnumerable<Immunization>> GetByPatientIdAsync(Guid patientId);

        Task<Immunization?> GetByIdAsync(Guid id);

        Task AddAsync(Immunization immunization);

        Task UpdateAsync(Immunization immunization);
    }
}
