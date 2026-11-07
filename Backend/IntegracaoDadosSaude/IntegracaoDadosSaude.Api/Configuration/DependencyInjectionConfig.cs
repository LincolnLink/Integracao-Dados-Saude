using IntegracaoDadosSaude.Domain.Interfaces;
using IntegracaoDadosSaude.Domain.Interfaces.Repositories;
using IntegracaoDadosSaude.Domain.Interfaces.Repositories.Clinical;
using IntegracaoDadosSaude.Infrastructure.Repositories;
using IntegracaoDadosSaude.Infrastructure.Repositories.Clinical;
using FluentValidation;
using IntegracaoDadosSaude.Application.DTOs.Organization;
using IntegracaoDadosSaude.Application.Validators.Organization;
using IntegracaoDadosSaude.Application.Interfaces;
using IntegracaoDadosSaude.Application.Services;

using IntegracaoDadosSaude.Infrastructure.UnitOfWork;

namespace IntegracaoDadosSaude.Api.Configuration
{
    public static class DependencyInjectionConfig
    {
        public static IServiceCollection AddDependencyInjection(
        this IServiceCollection services)
        {
            // Repositório genérico
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

            // Unit of Work
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            // Repositórios principais
            services.AddScoped<IPatientRepository, PatientRepository>();
            services.AddScoped<IOrganizationRepository, OrganizationRepository>();
            services.AddScoped<IPractitionerRepository, PractitionerRepository>();
            services.AddScoped<IPatientConsentRepository, PatientConsentRepository>();
            services.AddScoped<IAccessLogRepository, AccessLogRepository>();

            // Repositórios clínicos
            services.AddScoped<IAllergyIntoleranceRepository, AllergyIntoleranceRepository>();
            services.AddScoped<IConditionRepository, ConditionRepository>();
            services.AddScoped<IImmunizationRepository, ImmunizationRepository>();
            services.AddScoped<IMedicationRepository, MedicationRepository>();
            services.AddScoped<IObservationRepository, ObservationRepository>();
            services.AddScoped<IProcedureRepository, ProcedureRepository>();

            // FluentValidation - Organization
            services.AddScoped<IValidator<CreateOrganizationDto>, CreateOrganizationDtoValidator>();
            services.AddScoped<IValidator<UpdateOrganizationDto>, UpdateOrganizationDtoValidator>();

            // Services - Organization
            services.AddScoped<IOrganizationService, OrganizationService>();


            return services;
        }
    }
}
