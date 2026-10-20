using IntegracaoDadosSaude.Domain.Interfaces;
using IntegracaoDadosSaude.Domain.Interfaces.Repositories;
using IntegracaoDadosSaude.Domain.Interfaces.Repositories.Clinical;
using IntegracaoDadosSaude.Infrastructure.Repositories;
using IntegracaoDadosSaude.Infrastructure.Repositories.Clinical;
using FluentValidation;
using IntegracaoDadosSaude.Application.DTOs.Institution;
using IntegracaoDadosSaude.Application.Validators.Institution;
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
            services.AddScoped<IInstitutionRepository, InstitutionRepository>();
            services.AddScoped<IProfessionalRepository, ProfessionalRepository>();
            services.AddScoped<IPatientConsentRepository, PatientConsentRepository>();
            services.AddScoped<IAccessLogRepository, AccessLogRepository>();

            // Repositórios clínicos
            services.AddScoped<IAllergyRepository, AllergyRepository>();
            services.AddScoped<IConditionRepository, ConditionRepository>();
            services.AddScoped<IImmunizationRepository, ImmunizationRepository>();
            services.AddScoped<IMedicationRepository, MedicationRepository>();
            services.AddScoped<IObservationRepository, ObservationRepository>();
            services.AddScoped<IProcedureRepository, ProcedureRepository>();

            // FluentValidation - Institution
            services.AddScoped<IValidator<CreateInstitutionDto>, CreateInstitutionDtoValidator>();
            services.AddScoped<IValidator<UpdateInstitutionDto>, UpdateInstitutionDtoValidator>();

            // Services - Institution
            services.AddScoped<IInstitutionService, InstitutionService>();


            return services;
        }
    }
}
