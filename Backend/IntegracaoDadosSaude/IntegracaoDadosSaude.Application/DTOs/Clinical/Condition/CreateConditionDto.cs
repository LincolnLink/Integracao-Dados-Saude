
using System.Text.Json.Serialization;

namespace IntegracaoDadosSaude.Application.DTOs.Clinical.Condition
{
    public class CreateConditionDto
    {
        [JsonPropertyName("resourceType")]
        public string ResourceType { get; set; } = "Condition";

        [JsonPropertyName("subject")]
        public ConditionReferenceDto Subject { get; set; } = new();

        [JsonPropertyName("encounter")]
        public ConditionReferenceDto? Encounter { get; set; }

        [JsonPropertyName("clinicalStatus")]
        public ConditionCodeableConceptDto? ClinicalStatus
        { get; set; }

        [JsonPropertyName("verificationStatus")]
        public ConditionCodeableConceptDto? VerificationStatus
        { get; set; }

        [JsonPropertyName("code")]
        public ConditionCodeableConceptDto? Code { get; set; }

        [JsonPropertyName("onsetDateTime")]
        public DateTimeOffset? OnsetDateTime { get; set; }

        [JsonPropertyName("abatementDateTime")]
        public DateTimeOffset? AbatementDateTime { get; set; }

        [JsonPropertyName("recordedDate")]
        public DateTimeOffset? RecordedDate { get; set; }
    }
}
