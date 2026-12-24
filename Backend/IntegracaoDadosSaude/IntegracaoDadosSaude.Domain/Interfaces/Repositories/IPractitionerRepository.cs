
using IntegracaoDadosSaude.Domain.Entities;

namespace IntegracaoDadosSaude.Domain.Interfaces.Repositories
{
    public interface IPractitionerRepository
        : IGenericRepository<Practitioner>
    {
        Task<List<Practitioner>> GetAllWithDetailsAsync();

        Task<Practitioner?> GetByIdWithDetailsAsync(Guid id);

        Task<Practitioner?> GetByIdentifierAsync(
            string system, string value);

        void ReplaceDetails(
            Practitioner practitioner,
            List<PractitionerName> names,
            List<PractitionerIdentifier> identifiers,
            List<PractitionerTelecom> telecom,
            List<PractitionerAddress> addresses);
    }
}
