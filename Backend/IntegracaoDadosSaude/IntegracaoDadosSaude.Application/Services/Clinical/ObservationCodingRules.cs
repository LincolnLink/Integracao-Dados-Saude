using IntegracaoDadosSaude.Application.DTOs.Clinical.Observation;
using IntegracaoDadosSaude.Domain.Entities.Clinical;

namespace IntegracaoDadosSaude.Application.Services.Clinical;

internal static class ObservationCodingRules
{
    private const string Loinc = "http://loinc.org";
    private const string Ucum = "http://unitsofmeasure.org";
    private const string Category = "http://terminology.hl7.org/CodeSystem/observation-category";

    public static ObservationCodingDto? Single(ObservationCodeableConceptDto? concept,
        string field, bool required = false)
    {
        if (concept is null)
        {
            if (required) throw new ArgumentException($"Informe {field}.");
            return null;
        }
        var codes = concept.Coding;
        if (codes is { Count: > 1 })
            throw new ArgumentException($"O protótipo admite um único código em {field}.");
        if (codes is { Count: 1 })
        {
            if (string.IsNullOrWhiteSpace(codes[0]?.Code))
                throw new ArgumentException($"Código inválido em {field}.");
            return codes[0];
        }
        if (string.IsNullOrWhiteSpace(concept.Text))
            throw new ArgumentException($"Informe código ou texto em {field}.");
        return null;
    }

    // A mesma função determina o que pode ser reconstruído na leitura e na gravação.
    private static string? Additional(Observation o)
    {
        if (o.CategorySystem != Category || o.CategoryCode != "vital-signs" ||
            o.CodeSystem != Loinc) return null;

        bool HasPressure(string code) => o.Components.Any(c =>
            c.CodeSystem == Loinc && c.CodeValue == code &&
            c.QuantitySystem == Ucum && c.QuantityCode == "mm[Hg]" && c.QuantityValue.HasValue);

        return o.CodeValue switch
        {
            "55284-4" when HasPressure("8480-6") && HasPressure("8462-4") => "85354-9",
            "8331-1" when o.QuantitySystem == Ucum && o.QuantityCode == "Cel" &&
                          o.QuantityValue.HasValue => "8310-5",
            _ => null
        };
    }

    // Chamar após mapear categoria, quantidade e componentes.
    public static void SetMainCode(Observation o, ObservationCodeableConceptDto? concept)
    {
        if (concept == null) throw new ArgumentException("Informe code.");
        var list = concept.Coding;
        ObservationCodingDto? original;
        ObservationCodingDto? extra = null;
        if (list is { Count: 2 })
        {
            if (list.Any(c => c == null))
                throw new ArgumentException("Codificação nula em code.coding.");
            var primary = list.Where(c => c.System == Loinc &&
                c.Code is "55284-4" or "8331-1").ToArray();
            if (primary.Length != 1)
                throw new ArgumentException("Par de codificações não suportado em code.");
            original = primary[0];
            extra = ReferenceEquals(original, list[0]) ? list[1] : list[0];
        }
        else original = Single(concept, "code", true);

        o.CodeSystem = original?.System;
        o.CodeValue = original?.Code;
        o.CodeDisplay = original?.Display;
        o.CodeText = concept.Text;
        if (extra != null && (extra.System != Loinc || extra.Code == null ||
            extra.Code != Additional(o) || extra.Display != null))
            throw new ArgumentException("A segunda codificação não pode ser reconstruída sem perda.");
    }

    public static void AppendAdditional(Observation o, ObservationCodeableConceptDto result)
    {
        if (Additional(o) is string code &&
            !result.Coding.Any(c => c.System == Loinc && c.Code == code))
            result.Coding.Add(new ObservationCodingDto { System = Loinc, Code = code });
    }
}
