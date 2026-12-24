using FluentValidation;
using IntegracaoDadosSaude.Application.DTOs.Organization;
using IntegracaoDadosSaude.Application.Interfaces;
using IntegracaoDadosSaude.Application.Interfaces.Clinical;
using IntegracaoDadosSaude.Application.Services;
using IntegracaoDadosSaude.Application.Services.Clinical;
using IntegracaoDadosSaude.Application.Validators.Organization;
using IntegracaoDadosSaude.Domain.Interfaces;
using IntegracaoDadosSaude.Domain.Interfaces.Repositories;
using IntegracaoDadosSaude.Domain.Interfaces.Repositories.Clinical;
using IntegracaoDadosSaude.Infrastructure.Repositories;
using IntegracaoDadosSaude.Infrastructure.Repositories.Clinical;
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

            services.AddScoped<IOrganizationRepository, OrganizationRepository>();
            services.AddScoped<IPatientRepository, PatientRepository>();
            services.AddScoped<IPractitionerRepository, PractitionerRepository>();
            services.AddScoped<IImportHistoryRepository, ImportHistoryRepository>();
            services.AddScoped<IAccessLogRepository, AccessLogRepository>();

            // Repositórios clínicos
            services.AddScoped<IAllergyIntoleranceRepository, AllergyIntoleranceRepository>();
            services.AddScoped<IEncounterRepository, EncounterRepository>();
            services.AddScoped<IObservationRepository, ObservationRepository>();
            services.AddScoped<IConditionRepository, ConditionRepository>();
            services.AddScoped<IImmunizationRepository, ImmunizationRepository>();
            services.AddScoped<IProcedureRepository, ProcedureRepository>();
            services.AddScoped<IMedicationRequestRepository, MedicationRequestRepository>();
            services.AddScoped<IMedicationAdministrationRepository, MedicationAdministrationRepository>();

            // FluentValidation - Organization
            services.AddScoped<IValidator<CreateOrganizationDto>, CreateOrganizationDtoValidator>();
            services.AddScoped<IValidator<UpdateOrganizationDto>, UpdateOrganizationDtoValidator>();

            // Services - Organization
            services.AddScoped<IOrganizationService, OrganizationService>();
            services.AddScoped<IPatientService, PatientService>();
            services.AddScoped<IPractitionerService, PractitionerService>();
            services.AddScoped<IImportHistoryService, ImportHistoryService>();
            services.AddScoped<IAccessLogService, AccessLogService>();

            // Services - Clinical
            services.AddScoped<IEncounterService, EncounterService>();
            services.AddScoped<IObservationService, ObservationService>();
            services.AddScoped<IAllergyService, AllergyService>();
            services.AddScoped<IConditionService, ConditionService>();
            services.AddScoped<IImmunizationService, ImmunizationService>();
            services.AddScoped<IProcedureService, ProcedureService>();
            services.AddScoped<IMedicationRequestService, MedicationRequestService>();
            services.AddScoped<IMedicationAdministrationService, MedicationAdministrationService>();


            return services;
        }
    }
}
