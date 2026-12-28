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

            return services;
        }
    }
}
