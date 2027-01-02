using FluentValidation;
using IntegracaoDadosSaude.Application.DTOs.Clinical.Condition;

namespace IntegracaoDadosSaude.Application.Validators.Resources;

public sealed class ConditionDtoValidator : AbstractValidator<CreateConditionDto>
{
    public ConditionDtoValidator()
    {
        RuleFor(x => x.ResourceType).Equal("Condition")
            .WithMessage("O resourceType deve ser Condition.");
        RuleFor(x => x.Subject).Must(r => !string.IsNullOrWhiteSpace(r?.Reference))
            .WithMessage("Informe subject.reference.");
        RuleFor(x => x.Encounter!).Must(e => !string.IsNullOrWhiteSpace(e.Reference))
            .When(x => x.Encounter != null).WithMessage("Informe encounter.reference.");
        RuleFor(x => x.AbatementDateTime).Must((x, end) => !(end < x.OnsetDateTime))
            .WithMessage("O fim da condição não pode anteceder o início.");
    }
}
