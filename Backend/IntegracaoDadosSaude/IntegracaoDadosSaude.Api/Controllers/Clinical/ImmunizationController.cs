using IntegracaoDadosSaude.Application.DTOs.Clinical.Immunization;
using IntegracaoDadosSaude.Application.Interfaces.Clinical;
using Microsoft.AspNetCore.Mvc;

namespace IntegracaoDadosSaude.Api.Controllers
{
    [ApiController]
    [Route("api/immunizations")]
    public class ImmunizationController : ControllerBase
    {
        private readonly IImmunizationService _immunizationService;

        public ImmunizationController(
            IImmunizationService immunizationService)
        {
            _immunizationService = immunizationService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ImmunizationDto>>>
            GetAll()
        {
            var immunizations = await _immunizationService.GetAllAsync();

            return Ok(immunizations);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ImmunizationDto>> GetById(Guid id)
        {
            var immunization = await _immunizationService.GetByIdAsync(id);

            if (immunization is null)
                return NotFound();

            return Ok(immunization);
        }

        [HttpGet("by-patient/{patientId:guid}")]
        public async Task<ActionResult<IEnumerable<ImmunizationDto>>>
            GetByPatientId(Guid patientId)
        {
            var immunizations = await _immunizationService
                .GetByPatientIdAsync(patientId);

            return Ok(immunizations);
        }

        [HttpGet("by-encounter/{encounterId:guid}")]
        public async Task<ActionResult<IEnumerable<ImmunizationDto>>>
            GetByEncounterId(Guid encounterId)
        {
            var immunizations = await _immunizationService
                .GetByEncounterIdAsync(encounterId);

            return Ok(immunizations);
        }

        [HttpPost]
        public async Task<ActionResult<ImmunizationDto>> Create(
            [FromBody] CreateImmunizationDto dto)
        {
            try
            {
                var immunization = await _immunizationService
                    .CreateAsync(dto);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = immunization.Id },
                    immunization);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(
            Guid id,
            [FromBody] UpdateImmunizationDto dto)
        {
            try
            {
                var updated = await _immunizationService
                    .UpdateAsync(id, dto);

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