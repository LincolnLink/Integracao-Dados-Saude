using IntegracaoDadosSaude.Application.DTOs.Clinical.Medication;

namespace IntegracaoDadosSaude.Application.Services.Clinical
{
    internal static class MedicationRules
    {
        internal static Guid Id(string? value)
        {
            if (!Guid.TryParseExact(value, "D", out var id) ||
                id == Guid.Empty)
            {
                throw new ArgumentException(
                    "O identificador deve ser um UUID válido.");
            }

            return id;
        }

        internal static Guid Resolve(
            MedicationReferenceDto? item,
            string resourceType,
            IReadOnlyDictionary<string, Guid>? references)
        {
            var reference = item?.Reference;

            if (string.IsNullOrWhiteSpace(reference))
            {
                throw new ArgumentException(
                    $"A referência de {resourceType} é obrigatória.");
            }

            // Referências provenientes do Bundle Synthea.
            if (references is not null &&
                references.TryGetValue(
                    $"{resourceType}|{reference}",
                    out var mappedId) &&
                mappedId != Guid.Empty)
            {
                return mappedId;
            }

            // Referências provenientes da API.
            var prefix = $"{resourceType}/";

            if (reference.StartsWith(
                prefix,
                StringComparison.Ordinal))
            {
                return Id(reference[prefix.Length..]);
            }

            throw new ArgumentException(
                $"Referência de {resourceType} inválida ou não resolvida.");
        }

        internal static MedicationReferenceDto Ref(
            string resourceType,
            Guid id)
        {
            return new MedicationReferenceDto
            {
                Reference = $"{resourceType}/{id:D}"
            };
        }

        internal static MedicationCodingDto? Validate(
            MedicationConceptDto? concept)
        {
            if (concept is null)
            {
                throw new ArgumentException(
                    "O medicationCodeableConcept é obrigatório.");
            }

            if (concept.Coding is { Count: 0 or > 1 })
            {
                throw new ArgumentException(
                    "O protótipo suporta uma codificação por medicamento.");
            }

            var coding = concept.Coding?.FirstOrDefault();

            if (concept.Coding is not null && coding is null)
            {
                throw new ArgumentException(
                    "A codificação do medicamento é inválida.");
            }

            if (coding is not null &&
                string.IsNullOrWhiteSpace(coding.Code))
            {
                throw new ArgumentException(
                    "Informe o código do medicamento.");
            }

            if (coding is null &&
                string.IsNullOrWhiteSpace(concept.Text))
            {
                throw new ArgumentException(
                    "Informe o código ou o texto do medicamento.");
            }

            return coding;
        }

        internal static MedicationConceptDto Concept(
            string? system,
            string? code,
            string? display,
            string? text)
        {
            var hasCoding =
                !string.IsNullOrWhiteSpace(system) ||
                !string.IsNullOrWhiteSpace(code) ||
                !string.IsNullOrWhiteSpace(display);

            return new MedicationConceptDto
            {
                Text = text,

                Coding = hasCoding
                    ? new List<MedicationCodingDto>
                    {
                        new MedicationCodingDto
                        {
                            System = system,
                            Code = code,
                            Display = display
                        }
                    }
                    : null
            };
        }
    }
}