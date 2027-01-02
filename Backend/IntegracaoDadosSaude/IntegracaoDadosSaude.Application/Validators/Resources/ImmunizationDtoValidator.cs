using FluentValidation;
using IntegracaoDadosSaude.Application.DTOs.Clinical.Immunization;

namespace IntegracaoDadosSaude.Application.Validators.Resources;

public sealed class ImmunizationDtoValidator : AbstractValidator<CreateImmunizationDto>
{
    public ImmunizationDtoValidator()
    {
        RuleFor(x => x.ResourceType).Equal("Immunization")
            .WithMessage("O resourceType deve ser Immunization.");
        RuleFor(x => x.Patient).Must(r => !string.IsNullOrWhiteSpace(r?.Reference))
            .WithMessage("Informe patient.reference.");
        RuleFor(x => x.Status).Must(s => s is "completed" or "entered-in-error" or "not-done")
            .WithMessage("Status de imunização inválido.");
        RuleFor(x => x.VaccineCode).NotNull().WithMessage("O vaccineCode é obrigatório.");
        RuleFor(x => x.OccurrenceDateTime).NotEmpty().WithMessage("A data de ocorrência é obrigatória.");
    }
}
