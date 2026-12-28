using IntegracaoDadosSaude.Application.DTOs.Clinical.Procedure;

namespace IntegracaoDadosSaude.Application.Interfaces.Clinical
{
    public interface IProcedureService
    {
        Task<bool> ImportAsync(Guid id, CreateProcedureDto dto);

        Task<IEnumerable<ProcedureDto>> GetAllAsync();

        Task<ProcedureDto?> GetByIdAsync(Guid id);

        Task<IEnumerable<ProcedureDto>> GetByPatientIdAsync(
            Guid patientId);

        Task<IEnumerable<ProcedureDto>> GetByEncounterIdAsync(
            Guid encounterId);

        Task<ProcedureDto> CreateAsync(CreateProcedureDto dto);

        Task<bool> UpdateAsync(Guid id, UpdateProcedureDto dto);
    }
}