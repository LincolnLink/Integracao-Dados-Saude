
using System.Text.Json.Serialization;

namespace IntegracaoDadosSaude.Application.DTOs.Clinical.Allergy
{
    public class CreateAllergyIntoleranceDto
    {
        [JsonPropertyName("resourceType")]
        public string ResourceType { get; set; } = "AllergyIntolerance";

        [JsonPropertyName("patient")]
        public AllergyReferenceDto Patient { get; set; } = new();

        [JsonPropertyName("clinicalStatus")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public AllergyCodeableConceptDto? ClinicalStatus { get; set; }

        [JsonPropertyName("verificationStatus")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public AllergyCodeableConceptDto? VerificationStatus { get; set; }

        [JsonPropertyName("type")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Type { get; set; }

        [JsonPropertyName("category")]
        public List<string> Category { get; set; } = new();

        [JsonPropertyName("criticality")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Criticality { get; set; }

        [JsonPropertyName("code")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public AllergyCodeableConceptDto? Code { get; set; }

        [JsonPropertyName("recordedDate")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public DateTimeOffset? RecordedDate { get; set; }
    }
}
