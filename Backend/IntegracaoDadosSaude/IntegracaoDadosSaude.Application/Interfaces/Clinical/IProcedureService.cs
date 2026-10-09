using IntegracaoDadosSaude.Application.DTOs.Clinical.Procedure;

namespace IntegracaoDadosSaude.Application.Interfaces.Clinical
{
    public interface IProcedureService
    {
        Task<IEnumerable<ProcedureDto>> GetByPatientIdAsync(Guid patientId);

        Task<ProcedureDto?> GetByIdAsync(Guid id);

        Task<ProcedureDto> CreateAsync(CreateProcedureDto dto);

        Task<bool> UpdateAsync(Guid id, UpdateProcedureDto dto);
    }
}
