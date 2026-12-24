using System.Text.Json;
using System.Text.Json.Serialization;

namespace IntegracaoDadosSaude.Application.DTOs.Clinical.Medication
{
    public class CreateMedicationRequestDto
    {
        [JsonPropertyName("resourceType")]
        public required string ResourceType { get; set; }

        [JsonPropertyName("status")]
        public required string Status { get; set; }

        [JsonPropertyName("intent")]
        public required string Intent { get; set; }

        [JsonPropertyName("medicationCodeableConcept")]
        public required MedicationConceptDto MedicationCodeableConcept { get; set; }

        [JsonPropertyName("subject")]
        public required MedicationReferenceDto Subject { get; set; }

        [JsonPropertyName("encounter")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public MedicationReferenceDto? Encounter { get; set; }

        [JsonPropertyName("authoredOn")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public DateTimeOffset? AuthoredOn { get; set; }

        [JsonPropertyName("requester")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public MedicationReferenceDto? Requester { get; set; }

        [JsonPropertyName("reasonReference")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public List<MedicationReferenceDto>? ReasonReference { get; set; }

        [JsonPropertyName("dosageInstruction")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public JsonElement[]? DosageInstruction { get; set; }
    }
}