
using IntegracaoDadosSaude.Application.DTOs.Clinical.Observation;
using IntegracaoDadosSaude.Application.Interfaces.Clinical;
using Microsoft.AspNetCore.Mvc;

namespace IntegracaoDadosSaude.Api.Controllers
{
    [ApiController]
    [Route("api/observations")]
    public class ObservationController : ControllerBase
    {
        private readonly IObservationService _service;

        public ObservationController(IObservationService service)
        {
            _service = service;
        }

        // Listar observações
        [HttpGet]
        [ProducesResponseType(
            typeof(IEnumerable<ObservationDto>),
            StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            var observations = await _service.GetAllAsync();
            return Ok(observations);
        }

        // Buscar pelo ID
        [HttpGet("{id:guid}")]
        [ProducesResponseType(
            typeof(ObservationDto),
            StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(Guid id)
        {
            var observation = await _service.GetByIdAsync(id);

            return observation is null
                ? NotFound()
                : Ok(observation);
        }

        // Histórico de observações do paciente
        [HttpGet("by-patient/{patientId:guid}")]
        [ProducesResponseType(
            typeof(IEnumerable<ObservationDto>),
            StatusCodes.Status200OK)]
        public async Task<IActionResult> GetByPatientId(Guid patientId)
        {
            var observations =
                await _service.GetByPatientIdAsync(patientId);

            return Ok(observations);
        }

        // Observações de um atendimento
        [HttpGet("by-encounter/{encounterId:guid}")]
        [ProducesResponseType(
            typeof(IEnumerable<ObservationDto>),
            StatusCodes.Status200OK)]
        public async Task<IActionResult> GetByEncounterId(Guid encounterId)
        {
            var observations =
                await _service.GetByEncounterIdAsync(encounterId);

            return Ok(observations);
        }

        // Cadastrar observação
        [HttpPost]
        [ProducesResponseType(
            typeof(ObservationDto),
            StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create(
            [FromBody] CreateObservationDto dto)
        {
            try
            {
                var observation = await _service.CreateAsync(dto);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = observation.Id },
                    observation);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // Atualizar observação completa
        [HttpPut("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(
            Guid id,
            [FromBody] UpdateObservationDto dto)
        {
            try
            {
                var updated = await _service.UpdateAsync(id, dto);

                return updated ? NoContent() : NotFound();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
