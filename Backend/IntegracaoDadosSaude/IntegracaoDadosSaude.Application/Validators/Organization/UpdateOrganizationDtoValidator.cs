using System;
using FluentValidation;
using IntegracaoDadosSaude.Application.DTOs.Organization;
using IntegracaoDadosSaude.Application.Validators.Common;

namespace IntegracaoDadosSaude.Application.Validators.Organization
{
    public class UpdateOrganizationDtoValidator : AbstractValidator<UpdateOrganizationDto>
    {
        private const string CnpjSystem = "https://saude.gov.br/fhir/sid/cnpj";

        public UpdateOrganizationDtoValidator()
        {
            RuleFor(x => x.ResourceType)
                .Equal("Organization")
                .WithMessage("O resourceType deve ser Organization.");

            RuleFor(x => x.Id)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("O ID da organização é obrigatório.")
                .Must(id => Guid.TryParse(id, out _))
                .WithMessage("O ID da organização é inválido.");

            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("O nome da organização é obrigatório.");

            // O DTO inicia a lista vazia quando identifier é omitido.
            RuleFor(x => x.Identifier)
                .NotNull()
                .WithMessage("Omita identifier quando não houver identificadores.");

            RuleForEach(x => x.Identifier)
                .Cascade(CascadeMode.Stop)
                .NotNull()
                .WithMessage("A lista de identificadores não pode conter itens nulos.")
                .ChildRules(identifier =>
                {
                    identifier.RuleFor(i => i.System)
                        .NotEmpty()
                        .WithMessage("O system é obrigatório.");

                    identifier.RuleFor(i => i.Value)
                        .NotEmpty()
                        .WithMessage("O value é obrigatório.");

                    // As regras específicas só se aplicam ao identificador de CNPJ.
                    identifier.RuleFor(i => i.Value)
                        .Cascade(CascadeMode.Stop)
                        .Matches(@"^[0-9]{14}\z")
                        .WithMessage("O CNPJ deve conter 14 dígitos numéricos.")
                        .Must(CnpjValidation.IsValid)
                        .WithMessage("O CNPJ informado é inválido.")
                        .When(i => string.Equals(i.System?.Trim(), CnpjSystem, StringComparison.Ordinal)
                            && !string.IsNullOrWhiteSpace(i.Value));
                });
        }
    }
}
