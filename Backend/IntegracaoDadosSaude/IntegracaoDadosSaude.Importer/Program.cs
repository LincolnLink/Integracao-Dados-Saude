using IntegracaoDadosSaude.Api.Configuration;
using IntegracaoDadosSaude.Importer.Configuration;
using IntegracaoDadosSaude.Importer.Services;
using IntegracaoDadosSaude.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using System.Net.Http.Json;
using System.Text.Json;

namespace IntegracaoDadosSaude.Importer
{
    internal class Program
    {
        static async Task<int> Main(string[] args)
        {
            Console.WriteLine("=== IMPORTADOR FHIR R4 | TESTE DE PREPARAÇÃO ===");

            try
            {
                var builder = Host.CreateApplicationBuilder(
                    new HostApplicationBuilderSettings
                    {
                        Args = args,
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

                builder.Services.AddHttpClient("FhirValidator", client =>
                {
                    client.BaseAddress = new Uri(configuration["FhirValidator:BaseUrl"]
                        ?? throw new InvalidOperationException("URL do validador ausente."));

                    client.Timeout = TimeSpan.FromSeconds(
                        configuration.GetValue<int>("FhirValidator:TimeoutSeconds", 240));
                });

                using var host = builder.Build();
                await host.StartAsync();

                try
                {
                    await using var scope = host.Services.CreateAsyncScope();
                    var services = scope.ServiceProvider;

                    bool filesOk = await PrepareFilesAsync(services);
                    bool databaseOk = await CheckDatabaseAsync(services);
                    bool validatorOk = await CheckValidatorAsync(services, configuration);

                    Console.WriteLine("=== FIM DO TESTE DE PREPARAÇÃO | NENHUM DADO IMPORTADO ===");
                    return filesOk && databaseOk && validatorOk ? 0 : 1;
                }
                finally
                {
                    await host.StopAsync();
                }
            }
            catch (OptionsValidationException ex)
            {
                foreach (var failure in ex.Failures)
                    Console.WriteLine($"[ERRO] {failure}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERRO] Inicialização do importador: {ex.GetType().Name}.");
                Console.WriteLine("Confira o appsettings.json e os registros de serviços.");
            }

            return 1;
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

        private static async Task<bool> PrepareFilesAsync(IServiceProvider services)
        {
            var settings = services.GetRequiredService<IOptions<ImportSettings>>().Value;
            var reader = services.GetRequiredService<FileReaderService>();

            Console.WriteLine($"Entrada: {reader.GetInputDirectory()}");
            Console.WriteLine($"Limite por execução: {settings.MaxFiles}");

            try
            {
                // Prévia somente. Na importação, descontar os já processados antes do limite.
                var files = reader.GetJsonFiles().Take(settings.MaxFiles).ToList();

                if (files.Count == 0)
                {
                    Console.WriteLine("[AVISO] Nenhum arquivo JSON na pasta de entrada.");
                    return false;
                }

                Console.WriteLine($"[OK] Arquivos JSON selecionados: {files.Count}");
                var preparer = services.GetRequiredService<FhirPreparationService>();
                int prepared = 0, total = 0, retained = 0, displays = 0, codes = 0, extensions = 0;

                foreach (var path in files)
                {
                    Console.WriteLine(Path.GetFileName(path));
                    try
                    {
                        string json = await reader.ReadFileAsync(path);
                        var result = preparer.Prepare(json);

                        total += result.OriginalCount;
                        retained += result.RetainedCount;
                        displays += result.Changes.Count(c => c.Operation == "Ajuste de display");
                        codes += result.Changes.Count(c => c.Operation == "LOINC adicional");
                        extensions += result.Changes.Count(c => c.Operation == "Extensão fora do recorte");
                        prepared++;

                        Console.WriteLine($"  [PREPARADO] {result.RetainedCount} de " +
                            $"{result.OriginalCount} entradas mantidas. Fora do escopo: {result.ExcludedCount}.");
                    }
                    catch (JsonException ex)
                    {
                        Console.WriteLine($"  [ERRO] JSON inválido na linha {(ex.LineNumber ?? 0) + 1}.");
                    }
                    catch (InvalidDataException ex)
                    {
                        Console.WriteLine($"  [ERRO] {ex.Message}");
                    }
                    catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                    {
                        Console.WriteLine($"  [ERRO] Falha ao ler arquivo ({ex.GetType().Name}).");
                    }
                }

                Console.WriteLine($"Preparados: {prepared}/{files.Count} | Falhas: {files.Count - prepared}");
                Console.WriteLine($"Entradas dos preparados: {total} | Mantidas: {retained} | " +
                    $"Fora do escopo: {total - retained}");
                Console.WriteLine($"Displays ajustados: {displays} | LOINC adicionais: {codes} | " +
                    $"Extensões fora do recorte: {extensions}");
                Console.WriteLine("Somente preparação em memória. Validação FHIR dos arquivos pendente.");
                return prepared == files.Count;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                Console.WriteLine($"[ERRO] Pasta de entrada: {ex.Message}");
                return false;
            }
        }

        private static async Task<bool> CheckDatabaseAsync(IServiceProvider services)
        {
            try
            {
                var context = services.GetRequiredService<AppDbContext>();
                bool connected = await context.Database.CanConnectAsync();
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

        private static async Task<bool> CheckValidatorAsync(
            IServiceProvider services, IConfiguration configuration)
        {
            try
            {
                var factory = services.GetRequiredService<IHttpClientFactory>();
                using var client = factory.CreateClient("FhirValidator");
                var endpoint = configuration["FhirValidator:VersionEndpoint"] ?? "validator/version";
                var result = await client.GetFromJsonAsync<JsonElement>(endpoint);

                if (result.ValueKind == JsonValueKind.Object &&
                    result.TryGetProperty("validatorVersion", out var version) &&
                    version.ValueKind == JsonValueKind.String &&
                    !string.IsNullOrWhiteSpace(version.GetString()))
                {
                    Console.WriteLine($"[OK] Validador FHIR conectado. Versão: {version.GetString()}");
                    return true;
                }

                Console.WriteLine("[ERRO] O validador não informou a versão.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERRO] Consulta ao validador FHIR: {ex.GetType().Name}.");
            }

            return false;
        }
    }
}
