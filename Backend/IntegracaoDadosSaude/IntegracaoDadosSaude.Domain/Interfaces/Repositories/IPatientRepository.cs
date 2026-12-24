using IntegracaoDadosSaude.Domain.Entities;

namespace IntegracaoDadosSaude.Domain.Interfaces.Repositories
{
    public interface IPatientRepository : IGenericRepository<Patient>
    {
        Task<List<Patient>> GetAllWithDetailsAsync();

        Task<Patient?> GetByIdentifierAsync(string system, string value);

        Task<Patient?> GetByIdWithDetailsAsync(Guid id);

        Task<List<Patient>> FindByIdentifierCandidatesAsync(
            string system, string value);

        void ReplaceDetails(Patient patient, List<PatientName> names, List<PatientIdentifier> identifiers);
    }
}
