
using IntegracaoDadosSaude.Application.DTOs.Encounter;
using IntegracaoDadosSaude.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace IntegracaoDadosSaude.Api.Controllers
{
    [ApiController]
    [Route("api/encounters")]
    public class EncounterController : ControllerBase
    {
        private readonly IEncounterService _service;

        public EncounterController(IEncounterService service)
        {
            _service = service;
        }

        // Listar todos os atendimentos
        [HttpGet]
        [ProducesResponseType(
            typeof(IEnumerable<EncounterDto>),
            StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll([FromQuery] Guid? patient = null)
        {
            if (Request.Query.TryGetValue("patient", out var values) &&
                (values.Count != 1 || patient == null || patient == Guid.Empty))
                return BadRequest("Informe um único GUID válido em patient.");

            var encounters = patient.HasValue
                ? await _service.GetByPatientIdAsync(patient.Value)
                : await _service.GetAllAsync();
            return Ok(encounters);
        }

        // Consultar atendimento pelo ID
        [HttpGet("{id:guid}")]
        [ProducesResponseType(
            typeof(EncounterDto),
            StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(Guid id)
        {
            var encounter = await _service.GetByIdAsync(id);

            return encounter is null
                ? NotFound()
                : Ok(encounter);
        }

        // Histórico de atendimentos de um paciente
        [HttpGet("by-patient/{patientId:guid}")]
        [ProducesResponseType(
            typeof(IEnumerable<EncounterDto>),
            StatusCodes.Status200OK)]
        public async Task<IActionResult> GetByPatientId(
            Guid patientId)
        {
            var encounters =
                await _service.GetByPatientIdAsync(patientId);

            return Ok(encounters);
        }

        // Cadastrar atendimento
        [HttpPost]
        [ProducesResponseType(
            typeof(EncounterDto),
            StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create(
            [FromBody] CreateEncounterDto dto)
        {
            try
            {
                var encounter = await _service.CreateAsync(dto);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = encounter.Id },
                    encounter);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // Atualizar atendimento completo
        [HttpPut("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(
            Guid id,
            [FromBody] UpdateEncounterDto dto)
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
