using IntegracaoDadosSaude.Domain.Interfaces;
using IntegracaoDadosSaude.Infrastructure.Auditing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IntegracaoDadosSaude.Api.Auditing;

public static class AuditConfiguration
{
    public static IServiceCollection AddApiAudit(this IServiceCollection services)
    {
        services.Configure<MvcOptions>(o => o.Filters.Add<AuditResultFilter>());
        services.AddScoped<IApiAuditWriter, ApiAuditWriter>();
        services.AddAuthentication();
        services.AddAuthorization();
        services.AddSingleton<IAuthorizationMiddlewareResultHandler, ApiAuthorizationResultHandler>();
        return services;
    }
}
