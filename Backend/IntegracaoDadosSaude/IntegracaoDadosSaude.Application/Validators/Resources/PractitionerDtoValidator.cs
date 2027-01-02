using FluentValidation;
using IntegracaoDadosSaude.Application.DTOs.Practitioner;

namespace IntegracaoDadosSaude.Application.Validators.Resources;

public sealed class PractitionerDtoValidator : AbstractValidator<CreatePractitionerDto>
{
    public PractitionerDtoValidator()
    {
        RuleFor(x => x.ResourceType).Equal("Practitioner")
            .WithMessage("O resourceType deve ser Practitioner.");
        RuleFor(x => x.Gender).Must(g => g is null or "male" or "female" or "other" or "unknown")
            .WithMessage("Gênero administrativo inválido.");
        RuleForEach(x => x.Name).NotNull().WithMessage("Nome nulo.");
        RuleForEach(x => x.Identifier).Cascade(CascadeMode.Stop)
            .NotNull().WithMessage("Identificador nulo.")
            .ChildRules(i =>
            {
                i.RuleFor(x => x.System).NotEmpty().MaximumLength(300).WithName("identifier.system");
                i.RuleFor(x => x.Value).NotEmpty().MaximumLength(200).WithName("identifier.value");
            }); 
        RuleForEach(x => x.Telecom).NotNull().WithMessage("Contato nulo.");
        RuleForEach(x => x.Address).NotNull().WithMessage("Endereço nulo.");
    }
}
