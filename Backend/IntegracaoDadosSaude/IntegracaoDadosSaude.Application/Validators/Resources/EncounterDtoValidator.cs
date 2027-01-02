using FluentValidation;
using IntegracaoDadosSaude.Application.DTOs.Encounter;

namespace IntegracaoDadosSaude.Application.Validators.Resources;

public sealed class EncounterDtoValidator : AbstractValidator<CreateEncounterDto>
{
    public EncounterDtoValidator()
    {
        RuleFor(x => x.ResourceType).Equal("Encounter")
            .WithMessage("O resourceType deve ser Encounter.");
        RuleFor(x => x.Subject).Must(r => !string.IsNullOrWhiteSpace(r?.Reference))
            .WithMessage("Informe subject.reference.");
        RuleFor(x => x.Status).NotEmpty().MaximumLength(30).WithName("status");
        RuleFor(x => x.Class).Must(c => !string.IsNullOrWhiteSpace(c?.Code))
            .WithMessage("O código da classe do atendimento é obrigatório.");
        RuleForEach(x => x.Participant).NotNull().WithMessage("Participante nulo.");
        RuleForEach(x => x.Type).NotNull().WithMessage("Tipo de atendimento nulo.");
        RuleForEach(x => x.ReasonCode).NotNull().WithMessage("Motivo de atendimento nulo.");
    }
}
