using IntegracaoDadosSaude.Application.DTOs.Clinical.Medication;
using IntegracaoDadosSaude.Application.Interfaces.Clinical;
using Microsoft.AspNetCore.Mvc;

namespace IntegracaoDadosSaude.Api.Controllers
{
    [ApiController]
    [Route("api/medication-requests")]
    public class MedicationRequestController : ControllerBase
    {
        private readonly IMedicationRequestService _medicationRequestService;

        public MedicationRequestController(
            IMedicationRequestService medicationRequestService)
        {
            _medicationRequestService = medicationRequestService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<MedicationRequestDto>>>
            GetAll()
        {
            var medications = await _medicationRequestService
                .GetAllAsync();

            return Ok(medications);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<MedicationRequestDto>>
            GetById(Guid id)
        {
            var medication = await _medicationRequestService
                .GetByIdAsync(id);

            if (medication is null)
                return NotFound();

            return Ok(medication);
        }

        [HttpGet("by-patient/{patientId:guid}")]
        public async Task<ActionResult<IEnumerable<MedicationRequestDto>>>
            GetByPatientId(Guid patientId)
        {
            var medications = await _medicationRequestService
                .GetByPatientIdAsync(patientId);

            return Ok(medications);
        }

        [HttpGet("by-encounter/{encounterId:guid}")]
        public async Task<ActionResult<IEnumerable<MedicationRequestDto>>>
            GetByEncounterId(Guid encounterId)
        {
            var medications = await _medicationRequestService
                .GetByEncounterIdAsync(encounterId);

            return Ok(medications);
        }

        [HttpPost]
        public async Task<ActionResult<MedicationRequestDto>> Create(
            [FromBody] CreateMedicationRequestDto dto)
        {
            try
            {
                var medication = await _medicationRequestService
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
            [FromBody] UpdateMedicationRequestDto dto)
        {
            try
            {
                var updated = await _medicationRequestService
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