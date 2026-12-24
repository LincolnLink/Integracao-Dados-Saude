using System.Text.Json.Serialization;

namespace IntegracaoDadosSaude.Application.DTOs.Clinical.Medication
{
    public class CreateMedicationAdministrationDto
    {
        [JsonPropertyName("resourceType")]
        public required string ResourceType { get; set; }

        [JsonPropertyName("status")]
        public required string Status { get; set; }

        [JsonPropertyName("medicationCodeableConcept")]
        public required MedicationConceptDto MedicationCodeableConcept { get; set; }

        [JsonPropertyName("subject")]
        public required MedicationReferenceDto Subject { get; set; }

        [JsonPropertyName("context")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public MedicationReferenceDto? Context { get; set; }

        [JsonPropertyName("effectiveDateTime")]
        public required DateTimeOffset EffectiveDateTime { get; set; }

        [JsonPropertyName("reasonReference")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public List<MedicationReferenceDto>? ReasonReference { get; set; }
    }
}