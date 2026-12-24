
using IntegracaoDadosSaude.Application.DTOs.Practitioner;
using IntegracaoDadosSaude.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace IntegracaoDadosSaude.Api.Controllers
{
    [ApiController]
    [Route("api/practitioners")]
    public class PractitionerController : ControllerBase
    {
        private readonly IPractitionerService _practitionerService;

        public PractitionerController(
            IPractitionerService practitionerService)
        {
            _practitionerService = practitionerService;
        }

        // Listar profissionais
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PractitionerDto>>> GetAll()
        {
            var practitioners =
                await _practitionerService.GetAllAsync();

            return Ok(practitioners);
        }

        // Consultar profissional por ID
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<PractitionerDto>> GetById(Guid id)
        {
            var practitioner =
                await _practitionerService.GetByIdAsync(id);

            if (practitioner is null)
                return NotFound();

            return Ok(practitioner);
        }

        // Consultar por identificador FHIR
        [HttpGet("by-identifier")]
        public async Task<ActionResult<PractitionerDto>> GetByIdentifier(
            [FromQuery] string system,
            [FromQuery] string value)
        {
            if (string.IsNullOrWhiteSpace(system) ||
                string.IsNullOrWhiteSpace(value))
            {
                return BadRequest(
                    "Os parâmetros system e value são obrigatórios.");
            }

            var practitioner =
                await _practitionerService.GetByIdentifierAsync(
                    system, value);

            if (practitioner is null)
                return NotFound();

            return Ok(practitioner);
        }

        // Cadastrar profissional
        [HttpPost]
        public async Task<ActionResult<PractitionerDto>> Create(
            [FromBody] CreatePractitionerDto dto)
        {
            try
            {
                var practitioner =
                    await _practitionerService.CreateAsync(dto);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = practitioner.Id },
                    practitioner);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }

        // Atualizar profissional e dados auxiliares
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(
            Guid id,
            [FromBody] UpdatePractitionerDto dto)
        {
            try
            {
                var updated =
                    await _practitionerService.UpdateAsync(id, dto);

                if (!updated)
                    return NotFound();

                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }

        // Desativar profissional
        [HttpPatch("{id:guid}/deactivate")]
        public async Task<IActionResult> Deactivate(Guid id)
        {
            var deactivated =
                await _practitionerService.DeactivateAsync(id);

            if (!deactivated)
                return NotFound();

            return NoContent();
        }
    }
}
