
using IntegracaoDadosSaude.Application.DTOs.Organization;
using IntegracaoDadosSaude.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace IntegracaoDadosSaude.Api.Controllers
{
    [ApiController]
    [Route("api/organizations")]
    public class OrganizationController : ControllerBase
    {
        private readonly IOrganizationService _organizationService;

        public OrganizationController(
            IOrganizationService organizationService)
        {
            _organizationService = organizationService;
        }

        // Listar organizações com identificadores e dados auxiliares
        [HttpGet]
        [ProducesResponseType(
            typeof(IEnumerable<OrganizationDto>),
            StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAll()
        {
            var organizations =
                await _organizationService.GetAllAsync();

            return Ok(organizations);
        }

        // Buscar organização pelo ID
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(OrganizationDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetById(Guid id)
        {
            var organization =
                await _organizationService.GetByIdAsync(id);

            if (organization is null)
                return NotFound();

            return Ok(organization);
        }

        // Buscar organização pelo identificador FHIR
        [HttpGet("by-identifier")]
        [ProducesResponseType(typeof(OrganizationDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetByIdentifier(
            [FromQuery] string system,
            [FromQuery] string value)
        {
            if (string.IsNullOrWhiteSpace(system) ||
                string.IsNullOrWhiteSpace(value))
            {
                return BadRequest(
                    "Os parâmetros system e value são obrigatórios.");
            }

            var organization =
                await _organizationService.GetByIdentifierAsync(
                    system, value);

            if (organization is null)
                return NotFound();

            return Ok(organization);
        }

        // Cadastrar organização
        [HttpPost]
        [ProducesResponseType(typeof(OrganizationDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Create(
            [FromBody] CreateOrganizationDto dto)
        {
            var organization =
                await _organizationService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = organization.Id },
                organization);
        }

        // Atualizar organização e suas informações auxiliares
        [HttpPut("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update(
            Guid id,
            [FromBody] UpdateOrganizationDto dto)
        {
            var updated =
                await _organizationService.UpdateAsync(id, dto);

            if (!updated)
                return NotFound();

            return NoContent();
        }

        // Desativar organização sem excluir seus registros
        [HttpPatch("{id:guid}/deactivate")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Deactivate(Guid id)
        {
            var deactivated =
                await _organizationService.DeactivateAsync(id);

            if (!deactivated)
                return NotFound();

            return NoContent();
        }
    }
}
