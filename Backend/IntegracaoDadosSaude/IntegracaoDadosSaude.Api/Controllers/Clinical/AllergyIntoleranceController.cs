
using IntegracaoDadosSaude.Application.DTOs.Clinical.Allergy;
using IntegracaoDadosSaude.Application.Interfaces.Clinical;
using Microsoft.AspNetCore.Mvc;

namespace IntegracaoDadosSaude.Api.Controllers
{
    [ApiController]
    [Route("api/allergy-intolerances")]
    public class AllergyIntoleranceController : ControllerBase
    {
        private readonly IAllergyService _service;

        public AllergyIntoleranceController(IAllergyService service)
        {
            _service = service;
        }

        // Listar alergias
        [HttpGet]
        [ProducesResponseType(
            typeof(IEnumerable<AllergyIntoleranceDto>),
            StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            var allergies = await _service.GetAllAsync();

            return Ok(allergies);
        }

        // Consultar alergia por ID
        [HttpGet("{id:guid}")]
        [ProducesResponseType(
            typeof(AllergyIntoleranceDto),
            StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(Guid id)
        {
            var allergy = await _service.GetByIdAsync(id);

            return allergy is null
                ? NotFound()
                : Ok(allergy);
        }

        // Consultar alergias de um paciente
        [HttpGet("by-patient/{patientId:guid}")]
        [ProducesResponseType(
            typeof(IEnumerable<AllergyIntoleranceDto>),
            StatusCodes.Status200OK)]
        public async Task<IActionResult> GetByPatientId(
            Guid patientId)
        {
            var allergies =
                await _service.GetByPatientIdAsync(patientId);

            return Ok(allergies);
        }

        // Cadastrar alergia
        [HttpPost]
        [ProducesResponseType(
            typeof(AllergyIntoleranceDto),
            StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create(
            [FromBody] CreateAllergyIntoleranceDto dto)
        {
            try
            {
                var allergy = await _service.CreateAsync(dto);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = allergy.Id },
                    allergy);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // Atualizar alergia
        [HttpPut("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(
            Guid id,
            [FromBody] UpdateAllergyDto dto)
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
