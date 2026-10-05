using IntegracaoDadosSaude.Domain.Entities;

namespace IntegracaoDadosSaude.Domain.Interfaces
{
    public interface IAccessLogRepository
    {
        Task<IEnumerable<AccessLog>> GetByPatientIdAsync(Guid patientId);

        Task<IEnumerable<AccessLog>> GetByProfessionalIdAsync(Guid professionalId);

        Task<IEnumerable<AccessLog>> GetByInstitutionIdAsync(Guid institutionId);

        Task AddAsync(AccessLog accessLog);
    }
}
