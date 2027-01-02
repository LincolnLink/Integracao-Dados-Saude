using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;

namespace IntegracaoDadosSaude.Api.Auditing;

// Enquanto o login não tem esquema padrão, as rotas administrativas continuam fechadas.
// Quando houver um esquema, delegar a ele o challenge/forbid normalmente.
public sealed class ApiAuthorizationResultHandler(IAuthenticationSchemeProvider schemes)
    : IAuthorizationMiddlewareResultHandler
{
    private readonly AuthorizationMiddlewareResultHandler fallback = new();

    public async Task HandleAsync(RequestDelegate next, HttpContext context,
        AuthorizationPolicy policy, PolicyAuthorizationResult result)
    {
        if (!result.Succeeded && policy.AuthenticationSchemes.Count == 0)
        {
            var scheme = result.Forbidden ? await schemes.GetDefaultForbidSchemeAsync()
                                          : await schemes.GetDefaultChallengeSchemeAsync();
            if (scheme == null)
            {
                context.Response.StatusCode = result.Forbidden ? 403 : 401;
                return;
            }
        }
        await fallback.HandleAsync(next, context, policy, result);
    }
}
