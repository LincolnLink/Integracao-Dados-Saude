using FluentValidation;
using IntegracaoDadosSaude.Application.DTOs.Clinical.Medication;

namespace IntegracaoDadosSaude.Application.Validators.Resources;

public sealed class MedicationAdministrationDtoValidator : AbstractValidator<CreateMedicationAdministrationDto>
{
    public MedicationAdministrationDtoValidator()
    {
        RuleFor(x => x.ResourceType).Equal("MedicationAdministration")
            .WithMessage("O resourceType deve ser MedicationAdministration.");
        RuleFor(x => x.Subject).Must(r => !string.IsNullOrWhiteSpace(r?.Reference))
            .WithMessage("Informe subject.reference.");
        RuleFor(x => x.Status).Must(s => s is "in-progress" or "not-done" or "on-hold" or
            "completed" or "entered-in-error" or "stopped" or "unknown")
            .WithMessage("Status da administração inválido.");
        RuleFor(x => x.EffectiveDateTime).NotEmpty().WithMessage("A data da administração é obrigatória.");
        RuleFor(x => x.MedicationCodeableConcept).NotNull().WithMessage("Informe o medicamento.");
        RuleForEach(x => x.ReasonReference).NotNull().WithMessage("Referência de motivo nula.");
    }
}
