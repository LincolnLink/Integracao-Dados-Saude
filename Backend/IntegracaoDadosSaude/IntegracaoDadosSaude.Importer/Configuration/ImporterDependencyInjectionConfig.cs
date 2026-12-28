using IntegracaoDadosSaude.Application.Interfaces;
using IntegracaoDadosSaude.Application.Services;
using IntegracaoDadosSaude.Importer.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace IntegracaoDadosSaude.Importer.Configuration
{
    public static class ImporterDependencyInjectionConfig
    {
        public static IServiceCollection AddImporterDependencyInjection(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddOptions<ImportSettings>()
                .Bind(configuration.GetRequiredSection(ImportSettings.SectionName))
                .Validate(x => !string.IsNullOrWhiteSpace(x.InputDirectory),
                    "A pasta de entrada é obrigatória.")
                .Validate(x => !string.IsNullOrWhiteSpace(x.ReportDirectory),
                    "A pasta de relatórios é obrigatória.")
                .Validate(x => x.MaxFiles >= 1 && x.MaxFiles <= 15,
                    "O limite de arquivos deve estar entre 1 e 15.")
                .ValidateOnStart();

            services.AddScoped<FileReaderService>();
            services.AddScoped<FhirPreparationService>();

            var fhir = configuration.GetRequiredSection("FhirValidator");
            if (fhir["FhirVersion"] != "4.0.1")
                throw new InvalidDataException("Configure FhirVersion como 4.0.1.");

            if (!Uri.TryCreate(fhir["BaseUrl"], UriKind.Absolute, out var url) ||
                !url.IsLoopback || url.Scheme is not ("http" or "https") ||
                !url.AbsolutePath.EndsWith('/') || url.UserInfo.Length != 0 ||
                url.Query.Length != 0 || url.Fragment.Length != 0)
                throw new InvalidDataException("Use a URL local do validador com barra final.");

            int seconds = fhir.GetValue("TimeoutSeconds", 240);
            if (seconds <= 0)
                throw new InvalidDataException("TimeoutSeconds precisa ser positivo.");

            services.AddHttpClient("FhirValidator", client =>
            {
                client.BaseAddress = url;
                client.Timeout = TimeSpan.FromSeconds(seconds);
            })
            .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
            {
                AllowAutoRedirect = false,
                UseProxy = false,
                UseCookies = false
            })
            .AddTypedClient<IFhirValidationService>(client => new FhirValidationService(
                client, fhir["ValidateEndpoint"] ?? "validate",
                fhir["VersionEndpoint"] ?? "validator/version"));

            services.AddScoped<FhirSessionManager>();
            services.AddScoped<CsvReportService>();
            services.AddScoped<BundleImportService>();
            services.AddScoped<ValidationBatchService>();

            return services;
        }
    }
}
