using IntegracaoDadosSaude.Api.Configuration;
using IntegracaoDadosSaude.Importer.Configuration;
using IntegracaoDadosSaude.Importer.Services;
using IntegracaoDadosSaude.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using IntegracaoDadosSaude.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace IntegracaoDadosSaude.Importer
{
    internal class Program
    {
        static async Task<int> Main(string[] args)
        {
            bool warmUp = args.Contains("--aquecer", StringComparer.OrdinalIgnoreCase);
            Console.WriteLine(warmUp ? "=== IMPORTADOR FHIR R4 | AQUECIMENTO ==="
                : "=== IMPORTADOR FHIR R4 | VALIDAÇÃO E GRAVAÇÃO CLÍNICA ===");

            try
            {
                var builder = Host.CreateApplicationBuilder(
                    new HostApplicationBuilderSettings
                    {
                        Args = args.Where(a => !a.Equals("--aquecer", StringComparison.OrdinalIgnoreCase)).ToArray(),
                        ContentRootPath = AppContext.BaseDirectory
                    });

                builder.Configuration.AddUserSecrets<Program>(optional: true);
                var configuration = builder.Configuration;

                builder.Services.AddDatabase(configuration);
                builder.Services.AddDependencyInjection();
                builder.Services.AddImporterDependencyInjection(configuration);

                // O appsettings.json fica na saída da compilação.
                // Entrada e Relatorios ficam na raiz do projeto durante o desenvolvimento.
                var root = GetImporterRoot();
                builder.Services.PostConfigure<ImportSettings>(settings =>
                {
                    if (!string.IsNullOrWhiteSpace(settings.InputDirectory))
                        settings.InputDirectory = Path.GetFullPath(settings.InputDirectory, root);

                    if (!string.IsNullOrWhiteSpace(settings.ReportDirectory))
                        settings.ReportDirectory = Path.GetFullPath(settings.ReportDirectory, root);
                });

                builder.Logging.AddFilter("System.Net.Http.HttpClient.FhirValidator", LogLevel.Warning);

                using var host = builder.Build();
                await host.StartAsync();

                try
                {
                    await using var scope = host.Services.CreateAsyncScope();
                    var services = scope.ServiceProvider;

                    if (!warmUp && !await CheckDatabaseAsync(services)) return 2;
                    var token = services.GetRequiredService<IHostApplicationLifetime>().ApplicationStopping;
                    var validator = services.GetRequiredService<IFhirValidationService>();
                    try
                    {
                        string version = await validator.GetVersionAsync(token);
                        Console.WriteLine($"[OK] Validador Java {version} | FHIR R4 4.0.1 | Sem terminologia remota");
                    }
                    catch (Exception ex) when (!token.IsCancellationRequested &&
                        ex is HttpRequestException or OperationCanceledException or
                            System.Text.Json.JsonException or InvalidDataException)
                    {
                        if (warmUp)
                        {
                            Console.WriteLine("[ERRO] Confira o contêiner do validador Java e a porta configurada.");
                            return 2;
                        }
                        Console.WriteLine("[AVISO] Versão indisponível. O lote tentará a validação por arquivo.");
                    }

                    if (warmUp)
                    {
                        var manager = services.GetRequiredService<FhirSessionManager>();
                        return await manager.WarmUpAsync(token);
                    }

                    var batch = services.GetRequiredService<ValidationBatchService>();
                    int result = await batch.RunAsync(token);
                    Console.WriteLine("=== FIM DA IMPORTAÇÃO | CONFIRA O HISTÓRICO E OS RELATÓRIOS ===");
                    return result;
                }
                finally
                {
                    await host.StopAsync();
                }
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException
                or System.Text.Json.JsonException)
            {
                Console.WriteLine($"Validação interrompida ou indisponível ({ex.GetType().Name}).");
                return 2;
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("Validação interrompida. O relatório pode estar incompleto.");
                return 2;
            }
            catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException)
            {
                Console.WriteLine($"[ERRO] {ex.Message}");
                return 2;
            }
            catch (OptionsValidationException ex)
            {
                foreach (var failure in ex.Failures)
                    Console.WriteLine($"[ERRO] {failure}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERRO] Execução do importador: {ex.GetType().Name}.");
                Console.WriteLine("Confira o appsettings.json e os registros de serviços.");
            }

            return 2;
        }

        private static string GetImporterRoot()
        {
            const string project = "IntegracaoDadosSaude.Importer.csproj";

            for (DirectoryInfo? dir = new(AppContext.BaseDirectory);
                 dir is not null; dir = dir.Parent)
            {
                if (File.Exists(Path.Combine(dir.FullName, project)))
                    return dir.FullName;
            }

            // Em uma publicação sem o .csproj, usa a pasta do executável.
            return AppContext.BaseDirectory;
        }

        private static async Task<bool> CheckDatabaseAsync(IServiceProvider services)
        {
            try
            {
                var context = services.GetRequiredService<AppDbContext>();
                bool connected = await context.Database.CanConnectAsync();
                if (connected) Console.WriteLine($"[SQL] Banco: {context.Database.GetDbConnection().Database}");
                Console.WriteLine(connected
                    ? "[OK] SQL Server conectado."
                    : "[ERRO] Confira o SQL Server e a DefaultConnection nos segredos.");
                return connected;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERRO] Conexão com o SQL Server: {ex.GetType().Name}.");
                return false;
            }
        }

    }
}
