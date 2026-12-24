
using System.Text.Json.Serialization;

namespace IntegracaoDadosSaude.Application.DTOs.Clinical.Condition
{
    public class ConditionReferenceDto
    {
        [JsonPropertyName("reference")]
        public string Reference { get; set; } = string.Empty;
    }

    public class ConditionCodingDto
    {
        [JsonPropertyName("system")]
        public string? System { get; set; }

        [JsonPropertyName("code")]
        public string? Code { get; set; }

        [JsonPropertyName("display")]
        public string? Display { get; set; }
    }

    public class ConditionCodeableConceptDto
    {
        [JsonPropertyName("coding")]
        public List<ConditionCodingDto> Coding { get; set; } = new();

        [JsonPropertyName("text")]
        public string? Text { get; set; }
    }
}
