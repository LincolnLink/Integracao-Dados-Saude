using System.Security.Claims;
using IntegracaoDadosSaude.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc.Controllers;

namespace IntegracaoDadosSaude.Api.Auditing;

public sealed class ApiAuditMiddleware(RequestDelegate next, IServiceScopeFactory scopes,
    ILogger<ApiAuditMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var action = context.GetEndpoint()?.Metadata.GetMetadata<ControllerActionDescriptor>();
        if (action == null || HttpMethods.IsOptions(context.Request.Method))
        {
            await next(context);
            return;
        }

        // Os controllers de recursos usam o nome FHIR. Consultas administrativas também são auditadas.
        var resourceType = action.ControllerName;
        var request = context.Request;
        var requestId = Guid.NewGuid().ToString("N");
        var resource = ParseId(request.RouteValues["id"]?.ToString());
        var patient = ParseId(request.RouteValues["patientId"]?.ToString());
        var encounter = ParseId(request.RouteValues["encounterId"]?.ToString());
        if (action.ActionName == "GetAll" && resourceType is "Observation" or "Encounter" &&
            request.Query.TryGetValue("patient", out var values) && values.Count == 1)
            patient = ParseId(values[0]);

        using var scope = logger.BeginScope(new Dictionary<string, object> { ["AuditRequestId"] = requestId });
        var recorded = false;
        async Task RecordAsync(int status)
        {
            if (recorded) return;
            recorded = true;
            try
            {
                var user = context.User.Identities.FirstOrDefault(i => i.IsAuthenticated);
                var actor = ParseId(user?.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? user?.FindFirst("sub")?.Value);
                var role = user?.FindFirst(user.RoleClaimType)?.Value ?? user?.FindFirst("role")?.Value;
                var practitioner = ParseId(user?.FindFirst("PractitionerId")?.Value);
                var target = resource ?? context.Items[typeof(AuditResultFilter)] as Guid?;
                var operation = new ApiOperation(requestId, resourceType, request.Method, status,
                    target, patient, encounter, user != null, actor,
                    role is { Length: > 0 and <= 50 } ? role : null, practitioner);

                // Uma desconexão do cliente não deve cancelar a gravação do histórico.
                using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));
                await using var auditScope = scopes.CreateAsyncScope();
                var writer = auditScope.ServiceProvider.GetRequiredService<IApiAuditWriter>();
                await writer.WriteAsync(operation, timeout.Token);
            }
            catch (Exception ex)
            {
                // Preservar o resultado clínico e sinalizar a lacuna sem expor dados do paciente.
                logger.LogCritical("Falha na auditoria {RequestId} ({ErrorType})", requestId, ex.GetType().Name);
                if (!context.Response.HasStarted) context.Response.Headers["X-Audit-Status"] = "failed";
            }
        }

        context.Response.OnStarting(async () =>
        {
            context.Response.Headers["X-Request-Id"] = requestId;
            await RecordAsync(context.Response.StatusCode);
        });
        try
        {
            await next(context);
            await RecordAsync(context.Response.StatusCode);
        }
        catch
        {
            await RecordAsync(context.RequestAborted.IsCancellationRequested ? 499 : 500);
            throw;
        }
    }

    private static Guid? ParseId(string? value) =>
        Guid.TryParse(value, out var id) && id != Guid.Empty ? id : null;
}
