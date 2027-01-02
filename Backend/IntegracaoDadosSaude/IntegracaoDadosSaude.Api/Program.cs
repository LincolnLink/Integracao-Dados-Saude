using IntegracaoDadosSaude.Api.Auditing;
using IntegracaoDadosSaude.Api.Configuration;
using IntegracaoDadosSaude.Api.Exceptions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDatabase(builder.Configuration);
builder.Services.AddDependencyInjection();
builder.Services.AddCorsConfiguration();

builder.Services.AddControllers();
builder.Services.AddApiAudit();
builder.Services.AddOpenApi();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/openapi/v1.json",
            "Integração de Dados de Saúde - API v1");
    });
}

app.UseHttpsRedirection();

app.UseRouting();
app.UseCors("Frontend");
app.UseMiddleware<ApiAuditMiddleware>();
app.UseExceptionHandler();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
