using FluentValidation;
using IntegracaoDadosSaude.Application.DTOs.Patient;

namespace IntegracaoDadosSaude.Application.Validators.Resources;

public sealed class PatientDtoValidator : AbstractValidator<CreatePatientDto>
{
    public PatientDtoValidator()
    {
        RuleFor(x => x.ResourceType).Equal("Patient")
            .WithMessage("O resourceType deve ser Patient.");
        RuleFor(x => x.Gender).Must(g => g is null or "male" or "female" or "other" or "unknown")
            .WithMessage("Gênero administrativo inválido.");
        RuleForEach(x => x.Name).NotNull().WithMessage("Nome nulo.");
        RuleForEach(x => x.Identifier).Cascade(CascadeMode.Stop)
            .NotNull().WithMessage("Identificador nulo.")
            .ChildRules(i =>
            {
                i.RuleFor(x => x.System).NotEmpty().MaximumLength(200).WithName("identifier.system");
                i.RuleFor(x => x.Value).NotEmpty().MaximumLength(100).WithName("identifier.value");
            });
    }
}
