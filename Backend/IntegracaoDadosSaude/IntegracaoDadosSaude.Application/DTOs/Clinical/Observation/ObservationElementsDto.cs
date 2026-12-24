
using System.Text.Json.Serialization;

namespace IntegracaoDadosSaude.Application.DTOs.Clinical.Observation
{
    public class ObservationReferenceDto
    {
        [JsonPropertyName("reference")]
        public string Reference { get; set; } = string.Empty;
    }

    public class ObservationCodingDto
    {
        [JsonPropertyName("system")]
        public string? System { get; set; }

        [JsonPropertyName("code")]
        public string? Code { get; set; }

        [JsonPropertyName("display")]
        public string? Display { get; set; }
    }

    public class ObservationCodeableConceptDto
    {
        [JsonPropertyName("coding")]
        public List<ObservationCodingDto> Coding { get; set; } = new();

        [JsonPropertyName("text")]
        public string? Text { get; set; }
    }

    public class ObservationQuantityDto
    {
        [JsonPropertyName("value")]
        public decimal? Value { get; set; }

        [JsonPropertyName("unit")]
        public string? Unit { get; set; }

        [JsonPropertyName("system")]
        public string? System { get; set; }

        [JsonPropertyName("code")]
        public string? Code { get; set; }
    }

    public class ObservationComponentDto
    {
        [JsonPropertyName("code")]
        public ObservationCodeableConceptDto Code { get; set; } = new();

        [JsonPropertyName("valueQuantity")]
        public ObservationQuantityDto? ValueQuantity { get; set; }
    }
}
