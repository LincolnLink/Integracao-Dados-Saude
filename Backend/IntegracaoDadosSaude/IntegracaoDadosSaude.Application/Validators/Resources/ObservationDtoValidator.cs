using FluentValidation;
using IntegracaoDadosSaude.Application.DTOs.Clinical.Observation;

namespace IntegracaoDadosSaude.Application.Validators.Resources;

public sealed class ObservationDtoValidator : AbstractValidator<CreateObservationDto>
{
    public ObservationDtoValidator()
    {
        RuleFor(x => x.ResourceType).Equal("Observation")
            .WithMessage("O resourceType deve ser Observation.");
        RuleFor(x => x.Subject).Must(r => !string.IsNullOrWhiteSpace(r?.Reference))
            .WithMessage("Informe subject.reference.");
        RuleFor(x => x.Status).NotEmpty().MaximumLength(30).WithName("status");
        RuleFor(x => x.Code).Must(c => !string.IsNullOrWhiteSpace(c?.Text) ||
            !string.IsNullOrWhiteSpace(c?.Coding?.FirstOrDefault()?.Code))
            .WithMessage("Informe um código ou texto em code.");
        RuleFor(x => x).Must(x => (x.ValueQuantity != null ? 1 : 0) +
            (x.ValueString != null ? 1 : 0) + (x.ValueCodeableConcept != null ? 1 : 0) <= 1)
            .WithMessage("Informe somente um tipo de value[x].");
        RuleForEach(x => x.Component).NotNull().WithMessage("Componente nulo.");
    }
}
