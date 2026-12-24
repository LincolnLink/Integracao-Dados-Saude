using IntegracaoDadosSaude.Domain.Entities.Clinical;

namespace IntegracaoDadosSaude.Domain.Interfaces.Repositories.Clinical
{
    public interface IImmunizationRepository : IGenericRepository<Immunization>
    {
        Task<IEnumerable<Immunization>> GetByPatientIdAsync(Guid patientId);

        Task<IEnumerable<Immunization>> GetByEncounterIdAsync(Guid encounterId);
    }
}