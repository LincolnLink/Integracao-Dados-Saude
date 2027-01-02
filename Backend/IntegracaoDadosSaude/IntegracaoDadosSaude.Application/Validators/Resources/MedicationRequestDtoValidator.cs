using FluentValidation;
using IntegracaoDadosSaude.Application.DTOs.Clinical.Medication;

namespace IntegracaoDadosSaude.Application.Validators.Resources;

public sealed class MedicationRequestDtoValidator : AbstractValidator<CreateMedicationRequestDto>
{
    public MedicationRequestDtoValidator()
    {
        RuleFor(x => x.ResourceType).Equal("MedicationRequest")
            .WithMessage("O resourceType deve ser MedicationRequest.");
        RuleFor(x => x.Subject).Must(r => !string.IsNullOrWhiteSpace(r?.Reference))
            .WithMessage("Informe subject.reference.");
        RuleFor(x => x.Status).Must(s => s is "active" or "on-hold" or "cancelled" or "completed"
            or "entered-in-error" or "stopped" or "draft" or "unknown")
            .WithMessage("Status da prescrição inválido.");
        RuleFor(x => x.Intent).Must(i => i is "proposal" or "plan" or "order" or "original-order"
            or "reflex-order" or "filler-order" or "instance-order" or "option")
            .WithMessage("Intent da prescrição inválido.");
        RuleFor(x => x.MedicationCodeableConcept).NotNull().WithMessage("Informe o medicamento.");
        RuleForEach(x => x.ReasonReference).NotNull().WithMessage("Referência de motivo nula.");
    }
}
