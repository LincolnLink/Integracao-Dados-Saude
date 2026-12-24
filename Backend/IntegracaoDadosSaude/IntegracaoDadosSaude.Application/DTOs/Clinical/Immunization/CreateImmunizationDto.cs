using System.Text.Json.Serialization;

namespace IntegracaoDadosSaude.Application.DTOs.Clinical.Immunization
{
    public class CreateImmunizationDto
    {
        [JsonPropertyName("resourceType")]
        public required string ResourceType { get; set; }

        [JsonPropertyName("status")]
        public required string Status { get; set; }

        [JsonPropertyName("vaccineCode")]
        public required ImmunizationCodeableConceptDto VaccineCode { get; set; }

        [JsonPropertyName("patient")]
        public required ImmunizationReferenceDto Patient { get; set; }

        [JsonPropertyName("encounter")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public ImmunizationReferenceDto? Encounter { get; set; }

        [JsonPropertyName("occurrenceDateTime")]
        public required DateTimeOffset OccurrenceDateTime { get; set; }

        [JsonPropertyName("primarySource")]
        public required bool PrimarySource { get; set; }
    }
}