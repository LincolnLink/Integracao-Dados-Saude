using System.Text.Json;
using System.Text.Json.Nodes;

namespace IntegracaoDadosSaude.Application.Services;

internal static class ImportComparison
{
    // Compara a projeção que o protótipo persiste. O SQL pode devolver as linhas
    // filhas em outra ordem. A ordem de given, prefix e line continua significativa.
    public static void EnsureSame<T>(T stored, T incoming)
    {
        if (!JsonNode.DeepEquals(Normalize(stored), Normalize(incoming)))
            throw new InvalidDataException("O ID já existe com dados diferentes. Nenhum dado foi sobrescrito.");
    }

    private static JsonObject Normalize<T>(T item)
    {
        var obj = JsonSerializer.SerializeToNode(item)!.AsObject();
        foreach (var key in new[] { "identifier", "address", "telecom", "name", "type",
                     "participant", "reasonCode", "reasonReference" })
        {
            if (obj[key] is not JsonArray { Count: > 1 } values) continue;
            obj[key] = new JsonArray(values.OrderBy(x => x?.ToJsonString(), StringComparer.Ordinal)
                .Select(x => x?.DeepClone()).ToArray());
        }
        return obj;
    }
}
