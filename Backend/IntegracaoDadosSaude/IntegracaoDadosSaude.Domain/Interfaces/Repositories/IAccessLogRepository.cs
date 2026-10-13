using IntegracaoDadosSaude.Domain.Entities;

namespace IntegracaoDadosSaude.Domain.Interfaces.Repositories
{
    public interface IAccessLogRepository : IGenericRepository<AccessLog>
    {
        Task<IEnumerable<AccessLog>> GetByPatientIdAsync(Guid patientId);

        Task<IEnumerable<AccessLog>> GetByProfessionalIdAsync(Guid professionalId);
    }
}
