using IntegracaoDadosSaude.Domain.Entities.Clinical;

namespace IntegracaoDadosSaude.Domain.Interfaces.Clinical
{
    public interface IMedicationRepository
    {
        Task<IEnumerable<Medication>> GetByPatientIdAsync(Guid patientId);

        Task<Medication?> GetByIdAsync(Guid id);

        Task AddAsync(Medication medication);

        Task UpdateAsync(Medication medication);
    }
}
