
using IntegracaoDadosSaude.Application.DTOs.Clinical.Condition;
using IntegracaoDadosSaude.Application.Interfaces.Clinical;
using Microsoft.AspNetCore.Mvc;

namespace IntegracaoDadosSaude.Api.Controllers
{
    [ApiController]
    [Route("api/conditions")]
    public class ConditionController : ControllerBase
    {
        private readonly IConditionService _service;

        public ConditionController(IConditionService service)
        {
            _service = service;
        }

        // Listar condições clínicas
        [HttpGet]
        [ProducesResponseType(
            typeof(IEnumerable<ConditionDto>),
            StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            var conditions = await _service.GetAllAsync();
            return Ok(conditions);
        }

        // Consultar condição por ID
        [HttpGet("{id:guid}")]
        [ProducesResponseType(
            typeof(ConditionDto),
            StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(Guid id)
        {
            var condition = await _service.GetByIdAsync(id);

            return condition is null
                ? NotFound()
                : Ok(condition);
        }

        // Consultar condições de um paciente
        [HttpGet("by-patient/{patientId:guid}")]
        [ProducesResponseType(
            typeof(IEnumerable<ConditionDto>),
            StatusCodes.Status200OK)]
        public async Task<IActionResult> GetByPatientId(
            Guid patientId)
        {
            var conditions =
                await _service.GetByPatientIdAsync(patientId);

            return Ok(conditions);
        }

        // Consultar condições de um atendimento
        [HttpGet("by-encounter/{encounterId:guid}")]
        [ProducesResponseType(
            typeof(IEnumerable<ConditionDto>),
            StatusCodes.Status200OK)]
        public async Task<IActionResult> GetByEncounterId(
            Guid encounterId)
        {
            var conditions =
                await _service.GetByEncounterIdAsync(encounterId);

            return Ok(conditions);
        }

        // Cadastrar condição
        [HttpPost]
        [ProducesResponseType(
            typeof(ConditionDto),
            StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create(
            [FromBody] CreateConditionDto dto)
        {
            try
            {
                var condition = await _service.CreateAsync(dto);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = condition.Id },
                    condition);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // Atualizar condição
        [HttpPut("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(
            Guid id,
            [FromBody] UpdateConditionDto dto)
        {
            try
            {
                var updated = await _service.UpdateAsync(id, dto);

                return updated
                    ? NoContent()
                    : NotFound();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
