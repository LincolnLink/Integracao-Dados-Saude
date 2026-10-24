using FluentValidation;
using IntegracaoDadosSaude.Application.DTOs.Organization;
using IntegracaoDadosSaude.Application.Validators.Common;

namespace IntegracaoDadosSaude.Application.Validators.Organization
{
    public class CreateOrganizationDtoValidator : AbstractValidator<CreateOrganizationDto>
    {
        private const string CnpjSystem = "https://saude.gov.br/fhir/sid/cnpj";

        public CreateOrganizationDtoValidator()
        {
            RuleFor(x => x.ResourceType)
                .Equal("Organization")
                .WithMessage("O resourceType deve ser Organization.");

            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("O nome da organização é obrigatório.");

            RuleFor(x => x.Identifier)
                .NotNull()
                .Must(ids => ids != null &&
                    ids.Any(i => i != null &&
                        i.System == CnpjSystem))
                .WithMessage("O CNPJ da organização é obrigatório.");

            RuleForEach(x => x.Identifier)
                .ChildRules(identifier =>
                {
                    identifier.RuleFor(i => i.System)
                        .NotEmpty()
                        .WithMessage("O system é obrigatório.");

                    identifier.RuleFor(i => i.Value)
                        .NotEmpty()
                        .WithMessage("O value é obrigatório.");

                    identifier.RuleFor(i => i.Value)
                        .Cascade(CascadeMode.Stop)
                        .Matches(@"^\d{14}$")
                        .WithMessage("O CNPJ deve conter 14 dígitos numéricos.")
                        .Must(CnpjValidation.IsValid)
                        .WithMessage("O CNPJ informado é inválido.")
                        .When(i => i.System == CnpjSystem);
                });
        }
    }
}
