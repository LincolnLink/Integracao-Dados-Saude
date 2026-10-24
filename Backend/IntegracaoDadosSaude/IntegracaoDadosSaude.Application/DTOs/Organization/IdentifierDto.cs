using System.Text.Json.Serialization;

namespace IntegracaoDadosSaude.Application.DTOs.Organization
{
    public class IdentifierDto
    {
        [JsonPropertyName("system")]
        public string System { get; set; } = string.Empty;

        [JsonPropertyName("value")]
        public string Value { get; set; } = string.Empty;
    }
}
