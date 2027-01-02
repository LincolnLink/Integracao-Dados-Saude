using IntegracaoDadosSaude.Application.DTOs.Clinical.Allergy;
using IntegracaoDadosSaude.Application.DTOs.Clinical.Condition;
using IntegracaoDadosSaude.Application.DTOs.Clinical.Immunization;
using IntegracaoDadosSaude.Application.DTOs.Clinical.Medication;
using IntegracaoDadosSaude.Application.DTOs.Clinical.Observation;
using IntegracaoDadosSaude.Application.DTOs.Clinical.Procedure;
using IntegracaoDadosSaude.Application.DTOs.Encounter;
using IntegracaoDadosSaude.Application.DTOs.Patient;
using IntegracaoDadosSaude.Application.DTOs.Practitioner;
using IntegracaoDadosSaude.Application.Validators.Resources;
using FluentValidation;
using IntegracaoDadosSaude.Application.DTOs.Organization;
using IntegracaoDadosSaude.Application.Interfaces;
using IntegracaoDadosSaude.Application.Interfaces.Auditing;
using IntegracaoDadosSaude.Application.Interfaces.Clinical;
using IntegracaoDadosSaude.Application.Services;
using IntegracaoDadosSaude.Application.Services.Auditing;
using IntegracaoDadosSaude.Application.Services.Clinical;
using IntegracaoDadosSaude.Application.Validators.Organization;
using IntegracaoDadosSaude.Domain.Interfaces;
using IntegracaoDadosSaude.Domain.Interfaces.Repositories;
using IntegracaoDadosSaude.Domain.Interfaces.Repositories.Auditing;
using IntegracaoDadosSaude.Domain.Interfaces.Repositories.Clinical;
using IntegracaoDadosSaude.Infrastructure.Repositories;
using IntegracaoDadosSaude.Infrastructure.Repositories.Auditing;
using IntegracaoDadosSaude.Infrastructure.Repositories.Clinical;
using IntegracaoDadosSaude.Infrastructure.UnitOfWork;
using Microsoft.Extensions.DependencyInjection;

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

            // Repositórios - Auditoria           
            services.AddScoped<IAccessLogRepository, AccessLogRepository>();
            services.AddScoped<IAuditEventRepository, AuditEventRepository>();
            services.AddScoped<IImportHistoryRepository, ImportHistoryRepository>();

            // Repositórios principais
            services.AddScoped<IOrganizationRepository, OrganizationRepository>();
            services.AddScoped<IPatientRepository, PatientRepository>();
            services.AddScoped<IPractitionerRepository, PractitionerRepository>();
            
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


            // Os DTOs de atualização destes recursos herdam do DTO de criação.
            services.AddScoped<IValidator<CreatePatientDto>, PatientDtoValidator>();
            services.AddScoped<IValidator<CreatePractitionerDto>, PractitionerDtoValidator>();
            services.AddScoped<IValidator<CreateAllergyIntoleranceDto>, AllergyIntoleranceDtoValidator>();
            services.AddScoped<IValidator<CreateConditionDto>, ConditionDtoValidator>();
            services.AddScoped<IValidator<CreateEncounterDto>, EncounterDtoValidator>();
            services.AddScoped<IValidator<CreateObservationDto>, ObservationDtoValidator>();
            services.AddScoped<IValidator<CreateProcedureDto>, ProcedureDtoValidator>();
            services.AddScoped<IValidator<CreateImmunizationDto>, ImmunizationDtoValidator>();
            services.AddScoped<IValidator<CreateMedicationAdministrationDto>, MedicationAdministrationDtoValidator>();
            services.AddScoped<IValidator<CreateMedicationRequestDto>, MedicationRequestDtoValidator>();

            // Services - Auditoria
            services.AddScoped<IAccessLogService, AccessLogService>();
            services.AddScoped<IAuditEventService, AuditEventService>();
            services.AddScoped<IImportHistoryService, ImportHistoryService>();

            // Services - Organization
            services.AddScoped<IOrganizationService, OrganizationService>();
            services.AddScoped<IPatientService, PatientService>();
            services.AddScoped<IPractitionerService, PractitionerService>();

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
