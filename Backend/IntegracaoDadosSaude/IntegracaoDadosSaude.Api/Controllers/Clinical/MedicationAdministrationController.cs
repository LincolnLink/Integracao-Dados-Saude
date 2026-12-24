using IntegracaoDadosSaude.Application.DTOs.Clinical.Medication;
using IntegracaoDadosSaude.Application.Interfaces.Clinical;
using Microsoft.AspNetCore.Mvc;

namespace IntegracaoDadosSaude.Api.Controllers
{
    [ApiController]
    [Route("api/medication-administrations")]
    public class MedicationAdministrationController : ControllerBase
    {
        private readonly IMedicationAdministrationService
            _medicationAdministrationService;

        public MedicationAdministrationController(
            IMedicationAdministrationService medicationAdministrationService)
        {
            _medicationAdministrationService =
                medicationAdministrationService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<MedicationAdministrationDto>>>
            GetAll()
        {
            var medications = await _medicationAdministrationService
                .GetAllAsync();

            return Ok(medications);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<MedicationAdministrationDto>>
            GetById(Guid id)
        {
            var medication = await _medicationAdministrationService
                .GetByIdAsync(id);

            if (medication is null)
                return NotFound();

            return Ok(medication);
        }

        [HttpGet("by-patient/{patientId:guid}")]
        public async Task<ActionResult<IEnumerable<MedicationAdministrationDto>>>
            GetByPatientId(Guid patientId)
        {
            var medications = await _medicationAdministrationService
                .GetByPatientIdAsync(patientId);

            return Ok(medications);
        }

        [HttpGet("by-encounter/{encounterId:guid}")]
        public async Task<ActionResult<IEnumerable<MedicationAdministrationDto>>>
            GetByEncounterId(Guid encounterId)
        {
            var medications = await _medicationAdministrationService
                .GetByEncounterIdAsync(encounterId);

            return Ok(medications);
        }

        [HttpPost]
        public async Task<ActionResult<MedicationAdministrationDto>> Create(
            [FromBody] CreateMedicationAdministrationDto dto)
        {
            try
            {
                var medication = await _medicationAdministrationService
                    .CreateAsync(dto);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = medication.Id },
                    medication);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(
            Guid id,
            [FromBody] UpdateMedicationAdministrationDto dto)
        {
            try
            {
                var updated = await _medicationAdministrationService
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