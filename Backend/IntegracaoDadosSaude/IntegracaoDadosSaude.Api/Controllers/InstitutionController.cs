using IntegracaoDadosSaude.Application.DTOs.Institution;
using IntegracaoDadosSaude.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace IntegracaoDadosSaude.Api.Controllers
{
    [ApiController]
    [Route("api/institutions")]
    public class InstitutionController : ControllerBase
    {
        private readonly IInstitutionService _institutionService;

        public InstitutionController(IInstitutionService institutionService)
        {
            _institutionService = institutionService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<InstitutionDto>),StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAll()
        {
            var institutions = await _institutionService.GetAllAsync();

            return Ok(institutions);
        }

        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(InstitutionDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetById(Guid id)
        {
            var institution = await _institutionService.GetByIdAsync(id);

            if (institution is null)
                return NotFound();

            return Ok(institution);
        }

        [HttpPost]
        [ProducesResponseType(typeof(InstitutionDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Create(CreateInstitutionDto dto)
        {
            var institution = await _institutionService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = institution.Id },
                institution);
        }

        [HttpPut("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update(Guid id, UpdateInstitutionDto dto)
        {
            var updated = await _institutionService.UpdateAsync(id, dto);

            if (!updated)
                return NotFound();

            return NoContent();
        }
    }
}
