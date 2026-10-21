using FluentValidation;
using IntegracaoDadosSaude.Application.DTOs.Institution;
using IntegracaoDadosSaude.Application.Validators.Common;

namespace IntegracaoDadosSaude.Application.Validators.Institution
{
    public class CreateInstitutionDtoValidator : AbstractValidator<CreateInstitutionDto>
    {
        public CreateInstitutionDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("O nome da instituição é obrigatório.");

            RuleFor(x => x.Cnpj)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("O CNPJ é obrigatório.")
                .Matches(@"^\d{14}$")
                .WithMessage("O CNPJ deve conter exatamente 14 dígitos numéricos.")
                .Must(CnpjValidation.IsValid)
                .WithMessage("O CNPJ informado é matematicamente inválido.");
        }
    }
}
