using IntegracaoDadosSaude.Application.DTOs.Clinical.Procedure;
using IntegracaoDadosSaude.Application.Interfaces.Clinical;
using Microsoft.AspNetCore.Mvc;

namespace IntegracaoDadosSaude.Api.Controllers
{
    [ApiController]
    [Route("api/procedures")]
    public class ProcedureController : ControllerBase
    {
        private readonly IProcedureService _procedureService;

        public ProcedureController(IProcedureService procedureService)
        {
            _procedureService = procedureService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProcedureDto>>>
            GetAll()
        {
            var procedures = await _procedureService.GetAllAsync();

            return Ok(procedures);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ProcedureDto>> GetById(Guid id)
        {
            var procedure = await _procedureService.GetByIdAsync(id);

            if (procedure is null)
                return NotFound();

            return Ok(procedure);
        }

        [HttpGet("by-patient/{patientId:guid}")]
        public async Task<ActionResult<IEnumerable<ProcedureDto>>>
            GetByPatientId(Guid patientId)
        {
            var procedures = await _procedureService
                .GetByPatientIdAsync(patientId);

            return Ok(procedures);
        }

        [HttpGet("by-encounter/{encounterId:guid}")]
        public async Task<ActionResult<IEnumerable<ProcedureDto>>>
            GetByEncounterId(Guid encounterId)
        {
            var procedures = await _procedureService
                .GetByEncounterIdAsync(encounterId);

            return Ok(procedures);
        }

        [HttpPost]
        public async Task<ActionResult<ProcedureDto>> Create(
            [FromBody] CreateProcedureDto dto)
        {
            try
            {
                var procedure = await _procedureService.CreateAsync(dto);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = procedure.Id },
                    procedure);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(
            Guid id,
            [FromBody] UpdateProcedureDto dto)
        {
            try
            {
                var updated = await _procedureService.UpdateAsync(id, dto);

                if (!updated)
                    return NotFound();

                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}