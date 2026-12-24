
using IntegracaoDadosSaude.Application.DTOs.Patient;
using IntegracaoDadosSaude.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace IntegracaoDadosSaude.Api.Controllers
{
    [ApiController]
    [Route("api/patients")]
    public class PatientController : ControllerBase
    {
        private readonly IPatientService _patientService;

        public PatientController(IPatientService patientService)
        {
            _patientService = patientService;
        }

        // Listar pacientes
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PatientDto>>> GetAll()
        {
            var patients = await _patientService.GetAllAsync();

            return Ok(patients);
        }

        // Buscar paciente por ID
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<PatientDto>> GetById(Guid id)
        {
            var patient = await _patientService.GetByIdAsync(id);

            if (patient is null)
                return NotFound();

            return Ok(patient);
        }

        // Buscar paciente por identificador FHIR
        [HttpGet("by-identifier")]
        public async Task<ActionResult<PatientDto>> GetByIdentifier(
            [FromQuery] string system,
            [FromQuery] string value)
        {
            if (string.IsNullOrWhiteSpace(system) ||
                string.IsNullOrWhiteSpace(value))
            {
                return BadRequest(
                    "Os parâmetros system e value são obrigatórios.");
            }

            try
            {
                var patient = await _patientService
                    .GetByIdentifierAsync(system, value);

                if (patient is null)
                    return NotFound();

                return Ok(patient);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }

        // Cadastrar paciente
        [HttpPost]
        public async Task<ActionResult<PatientDto>> Create(
            [FromBody] CreatePatientDto dto)
        {
            try
            {
                var patient = await _patientService.CreateAsync(dto);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = patient.Id },
                    patient);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // Atualizar paciente e seus dados relacionados
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(
            Guid id,
            [FromBody] UpdatePatientDto dto)
        {
            try
            {
                var updated = await _patientService.UpdateAsync(id, dto);

                if (!updated)
                    return NotFound();

                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // Desativar paciente sem excluir o prontuário
        [HttpPatch("{id:guid}/deactivate")]
        public async Task<IActionResult> Deactivate(Guid id)
        {
            var deactivated = await _patientService.DeactivateAsync(id);

            if (!deactivated)
                return NotFound();

            return NoContent();
        }
    }
}
