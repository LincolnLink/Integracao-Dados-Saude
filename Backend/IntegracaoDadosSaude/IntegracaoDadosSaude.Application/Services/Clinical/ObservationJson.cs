using System.Collections;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using IntegracaoDadosSaude.Application.DTOs.Clinical.Observation;

namespace IntegracaoDadosSaude.Application.Services.Clinical;

// Restringe as regras aos DTOs de Observation. Coleções de resultados vazias continuam [].
public static class ObservationJson
{
    private static readonly JsonSerializerOptions Options = BuildOptions();

    private static JsonSerializerOptions BuildOptions()
    {
        var resolver = new DefaultJsonTypeInfoResolver();
        resolver.Modifiers.Add(type =>
        {
            if (type.Kind != JsonTypeInfoKind.Object ||
                type.Type.Namespace != typeof(ObservationDto).Namespace) return;

            foreach (var property in type.Properties)
                if (typeof(ICollection).IsAssignableFrom(property.PropertyType))
                    property.ShouldSerialize = (_, value) => value is ICollection { Count: > 0 };
        });
        return new JsonSerializerOptions
        {
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            TypeInfoResolver = resolver
        };
    }

    public static JsonElement Resource(ObservationDto dto) =>
        JsonSerializer.SerializeToElement(dto, Options);

    public static JsonElement List(IEnumerable<ObservationDto> items) =>
        JsonSerializer.SerializeToElement(items, Options);
}
