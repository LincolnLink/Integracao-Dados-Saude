using IntegracaoDadosSaude.Domain.Entities.Clinical;

namespace IntegracaoDadosSaude.Domain.Interfaces.Repositories.Clinical
{
    public interface IMedicationAdministrationRepository
        : IGenericRepository<MedicationAdministration>
    {
        Task<List<MedicationAdministration>> GetAllWithDetailsAsync();

        Task<MedicationAdministration?> GetByIdWithDetailsAsync(Guid id);

        Task<List<MedicationAdministration>> GetByPatientIdAsync(
            Guid patientId);

        Task<List<MedicationAdministration>> GetByEncounterIdAsync(
            Guid encounterId);

        Task<MedicationAdministration?> GetByIdForUpdateAsync(Guid id);

        Task<bool> ExistsAsync(Guid id);

        Task<List<Condition>> GetReasonsAsync(
            Guid patientId,
            Guid[] ids);
    }
}