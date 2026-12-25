using IntegracaoDadosSaude.Application.DTOs.Auditing;
using IntegracaoDadosSaude.Application.Interfaces.Auditing;
using IntegracaoDadosSaude.Domain.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IntegracaoDadosSaude.Api.Controllers
{
    [ApiController]
    [Route("api/audit-events")]
    [Authorize(Roles = "Administrador")]
    public class AuditEventController : ControllerBase
    {
        private readonly IAuditEventService _auditEventService;

        public AuditEventController(
            IAuditEventService auditEventService)
        {
            _auditEventService = auditEventService;
        }

        [HttpGet]
        public async Task<ActionResult<AuditEventPagedResultDto>> Search(
            [FromQuery] AuditEventFilter filter)
        {
            try
            {
                var result = await _auditEventService
                    .SearchAsync(filter);

                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<AuditEventDto>> GetById(
            Guid id)
        {
            var auditEvent = await _auditEventService
                .GetByIdAsync(id);

            if (auditEvent is null)
                return NotFound();

            return Ok(auditEvent);
        }

        [HttpGet("by-request")]
        public async Task<ActionResult<IEnumerable<AuditEventDto>>>
            GetByRequestId([FromQuery] string requestId)
        {
            try
            {
                var auditEvents = await _auditEventService
                    .GetByRequestIdAsync(requestId);

                return Ok(auditEvents);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }
    }
}