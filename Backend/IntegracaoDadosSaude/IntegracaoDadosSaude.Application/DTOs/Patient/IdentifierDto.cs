using System.Text.Json.Serialization;

namespace IntegracaoDadosSaude.Application.DTOs.Patient
{
    public class IdentifierDto
    {
        [JsonPropertyName("system")]
        public string? System { get; set; }

        [JsonPropertyName("value")]
        public string? Value { get; set; }
    }
}
