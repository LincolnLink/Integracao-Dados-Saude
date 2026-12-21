using IntegracaoDadosSaude.Domain.Entities;

namespace IntegracaoDadosSaude.Domain.Interfaces.Repositories
{
    public interface IPractitionerRepository : IGenericRepository<Practitioner>
    {
        //Task<Practitioner?> GetByRegistrationAsync(
        //    string councilType,
        //    string registrationNumber,
        //    string registrationState);
    }
}
