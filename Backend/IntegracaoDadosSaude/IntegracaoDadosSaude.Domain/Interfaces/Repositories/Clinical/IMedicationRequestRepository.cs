using IntegracaoDadosSaude.Domain.Entities.Clinical;

namespace IntegracaoDadosSaude.Domain.Interfaces.Repositories.Clinical
{
    public interface IMedicationRequestRepository
        : IGenericRepository<MedicationRequest>
    {
        Task<List<MedicationRequest>> GetAllWithDetailsAsync();

        Task<MedicationRequest?> GetByIdWithDetailsAsync(Guid id);

        Task<List<MedicationRequest>> GetByPatientIdAsync(Guid patientId);

        Task<List<MedicationRequest>> GetByEncounterIdAsync(Guid encounterId);

        Task<MedicationRequest?> GetByIdForUpdateAsync(Guid id);

        Task<bool> ExistsAsync(Guid id);

        Task<List<Condition>> GetReasonsAsync(
            Guid patientId,
            Guid[] ids);
    }
}