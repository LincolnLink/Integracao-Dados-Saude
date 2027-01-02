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
                .Must(id => Guid.TryParse(id, out var parsed) && parsed != Guid.Empty)
                .WithMessage("O ID da organização é inválido.");

            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("O nome da organização é obrigatório.");

            RuleFor(x => x.Name).MaximumLength(200).WithName("name");
            RuleForEach(x => x.Type).NotNull().WithMessage("Tipo de organização nulo.");
            RuleForEach(x => x.Address).NotNull().WithMessage("Endereço nulo.");
            RuleForEach(x => x.Telecom).NotNull().WithMessage("Contato nulo.");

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

                    identifier.RuleFor(i => i.System).MaximumLength(200).WithName("identifier.system");
                    identifier.RuleFor(i => i.Value).MaximumLength(100).WithName("identifier.value");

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
