
using System.Text.Json.Serialization;

namespace IntegracaoDadosSaude.Application.DTOs.Clinical.Observation
{
    public class CreateObservationDto
    {
        [JsonPropertyName("resourceType")]
        public string ResourceType { get; set; } = "Observation";

        [JsonPropertyName("status")]
        public string Status { get; set; } = string.Empty;

        [JsonPropertyName("category")]
        public List<ObservationCodeableConceptDto> Category
        { get; set; } = new();

        [JsonPropertyName("code")]
        public ObservationCodeableConceptDto Code { get; set; } = new();

        [JsonPropertyName("subject")]
        public ObservationReferenceDto Subject { get; set; } = new();

        [JsonPropertyName("encounter")]
        public ObservationReferenceDto? Encounter { get; set; }

        [JsonPropertyName("valueQuantity")]
        public ObservationQuantityDto? ValueQuantity { get; set; }

        [JsonPropertyName("valueCodeableConcept")]
        public ObservationCodeableConceptDto? ValueCodeableConcept
        { get; set; }

        [JsonPropertyName("valueString")]
        public string? ValueString { get; set; }

        [JsonPropertyName("effectiveDateTime")]
        public DateTimeOffset? EffectiveDateTime { get; set; }

        [JsonPropertyName("issued")]
        public DateTimeOffset? Issued { get; set; }

        [JsonPropertyName("component")]
        public List<ObservationComponentDto> Component
        { get; set; } = new();
    }
}
