using IntegracaoDadosSaude.Application.DTOs.AccessLog;
using IntegracaoDadosSaude.Application.Interfaces;
using IntegracaoDadosSaude.Domain.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IntegracaoDadosSaude.Api.Controllers
{
    [ApiController]
    [Route("api/access-logs")]
    [Authorize(Roles = "Administrador")]
    public class AccessLogController : ControllerBase
    {
        private readonly IAccessLogService _accessLogService;

        public AccessLogController(
            IAccessLogService accessLogService)
        {
            _accessLogService = accessLogService;
        }

        [HttpGet]
        public async Task<ActionResult<AccessLogPagedResultDto>> Search(
            [FromQuery] AccessLogFilter filter)
        {
            try
            {
                var result = await _accessLogService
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
        public async Task<ActionResult<AccessLogDto>> GetById(
            Guid id)
        {
            var accessLog = await _accessLogService
                .GetByIdAsync(id);

            if (accessLog is null)
                return NotFound();

            return Ok(accessLog);
        }

        [HttpGet("by-request")]
        public async Task<ActionResult<IEnumerable<AccessLogDto>>>
            GetByRequestId([FromQuery] string requestId)
        {
            try
            {
                var logs = await _accessLogService
                    .GetByRequestIdAsync(requestId);

                return Ok(logs);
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