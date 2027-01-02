using FluentValidation;
using IntegracaoDadosSaude.Application.DTOs.Clinical.Procedure;

namespace IntegracaoDadosSaude.Application.Validators.Resources;

public sealed class ProcedureDtoValidator : AbstractValidator<CreateProcedureDto>
{
    public ProcedureDtoValidator()
    {
        RuleFor(x => x.ResourceType).Equal("Procedure")
            .WithMessage("O resourceType deve ser Procedure.");
        RuleFor(x => x.Subject).Must(r => !string.IsNullOrWhiteSpace(r?.Reference))
            .WithMessage("Informe subject.reference.");
        RuleFor(x => x.Status).Must(s => s is "preparation" or "in-progress" or "not-done" or
            "on-hold" or "stopped" or "completed" or "entered-in-error" or "unknown")
            .WithMessage("Status do procedimento inválido.");
        RuleForEach(x => x.ReasonReference).NotNull().WithMessage("Referência de motivo nula.");
    }
}
