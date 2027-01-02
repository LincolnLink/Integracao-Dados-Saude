using IntegracaoDadosSaude.Application.DTOs.Organization;
using IntegracaoDadosSaude.Application.DTOs.Patient;
using IntegracaoDadosSaude.Application.DTOs.Practitioner;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace IntegracaoDadosSaude.Api.Auditing;

// Em POST e buscas por identificador, o ID só é conhecido após a execução da ação.
public sealed class AuditResultFilter : IResultFilter
{
    public void OnResultExecuting(ResultExecutingContext context)
    {
        var resourceId = context.Result switch
        {
            CreatedAtActionResult created => created.RouteValues?["id"]?.ToString(),
            OkObjectResult { Value: PatientDto p } => p.Id,
            OkObjectResult { Value: PractitionerDto p } => p.Id,
            OkObjectResult { Value: OrganizationDto o } => o.Id,
            _ => null
        };
        if (Guid.TryParse(resourceId, out var id) && id != Guid.Empty)
            context.HttpContext.Items[typeof(AuditResultFilter)] = id;
    }

    public void OnResultExecuted(ResultExecutedContext context) { }
}
