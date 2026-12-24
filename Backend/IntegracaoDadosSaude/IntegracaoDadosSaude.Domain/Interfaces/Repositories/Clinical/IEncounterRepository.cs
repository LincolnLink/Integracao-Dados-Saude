
using IntegracaoDadosSaude.Domain.Entities.Clinical;
using IntegracaoDadosSaude.Domain.Interfaces.Repositories;

namespace IntegracaoDadosSaude.Domain.Interfaces.Repositories.Clinical
{
    public interface IEncounterRepository: IGenericRepository<Encounter>
    {
        Task<List<Encounter>> GetAllWithDetailsAsync();

        Task<Encounter?> GetByIdWithDetailsAsync(Guid id);

        Task<List<Encounter>> GetByPatientIdAsync(Guid patientId);

        void ReplaceDetails(
            Encounter encounter,
            List<EncounterParticipant> participants,
            List<EncounterType> types,
            List<EncounterReasonCode> reasons,
            EncounterHospitalization? hospitalization);
    }
}
