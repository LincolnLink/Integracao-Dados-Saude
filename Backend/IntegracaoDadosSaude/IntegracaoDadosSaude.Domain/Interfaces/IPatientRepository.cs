using IntegracaoDadosSaude.Domain.Entities;

namespace IntegracaoDadosSaude.Domain.Interfaces
{
    public interface IPatientRepository
    {
        Task<IEnumerable<Patient>> GetAllAsync();

        Task<Patient?> GetByIdAsync(Guid id);

        Task<Patient?> GetByCpfAsync(string cpf);

        Task AddAsync(Patient patient);

        Task UpdateAsync(Patient patient);
    }
}