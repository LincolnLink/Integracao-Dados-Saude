using FluentValidation;
using IntegracaoDadosSaude.Application.DTOs.Clinical.Allergy;

namespace IntegracaoDadosSaude.Application.Validators.Resources;

public sealed class AllergyIntoleranceDtoValidator : AbstractValidator<CreateAllergyIntoleranceDto>
{
    public AllergyIntoleranceDtoValidator()
    {
        RuleFor(x => x.ResourceType).Equal("AllergyIntolerance")
            .WithMessage("O resourceType deve ser AllergyIntolerance.");
        RuleFor(x => x.Patient).Must(r => !string.IsNullOrWhiteSpace(r?.Reference))
            .WithMessage("Informe patient.reference.");
        RuleFor(x => x.Type).Must(t => t is null or "allergy" or "intolerance")
            .WithMessage("Tipo de alergia inválido.");
        RuleForEach(x => x.Category).NotEmpty().WithMessage("Categoria de alergia vazia.");
    }
}
