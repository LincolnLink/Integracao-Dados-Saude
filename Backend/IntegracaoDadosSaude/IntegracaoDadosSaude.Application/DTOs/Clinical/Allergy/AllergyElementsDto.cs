
using System.Text.Json.Serialization;

namespace IntegracaoDadosSaude.Application.DTOs.Clinical.Allergy
{
    public class AllergyReferenceDto
    {
        [JsonPropertyName("reference")]
        public string Reference { get; set; } = string.Empty;
    }

    public class AllergyCodingDto
    {
        [JsonPropertyName("system")]
        public string? System { get; set; }

        [JsonPropertyName("code")]
        public string? Code { get; set; }

        [JsonPropertyName("display")]
        public string? Display { get; set; }
    }

    public class AllergyCodeableConceptDto
    {
        [JsonPropertyName("coding")]
        public List<AllergyCodingDto> Coding { get; set; } = new();

        [JsonPropertyName("text")]
        public string? Text { get; set; }
    }
}

