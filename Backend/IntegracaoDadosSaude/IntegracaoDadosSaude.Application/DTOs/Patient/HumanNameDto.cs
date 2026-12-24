
using System.Text.Json.Serialization;

namespace IntegracaoDadosSaude.Application.DTOs.Patient
{
    public class HumanNameDto
    {
        [JsonPropertyName("use")]
        public string? Use { get; set; }

        [JsonPropertyName("text")]
        public string? Text { get; set; }

        [JsonPropertyName("family")]
        public string? Family { get; set; }

        [JsonPropertyName("given")]
        public List<string> Given { get; set; } = new();

        [JsonPropertyName("prefix")]
        public List<string> Prefix { get; set; } = new();

        [JsonPropertyName("suffix")]
        public List<string> Suffix { get; set; } = new();
    }
}
