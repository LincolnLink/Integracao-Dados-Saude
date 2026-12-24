using System.Text.Json.Serialization;

namespace IntegracaoDadosSaude.Application.DTOs.Clinical.Procedure
{
    public class CreateProcedureDto
    {
        [JsonPropertyName("resourceType")]
        public required string ResourceType { get; set; }

        [JsonPropertyName("status")]
        public required string Status { get; set; }

        [JsonPropertyName("code")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public ProcedureCodeableConceptDto? Code { get; set; }

        [JsonPropertyName("subject")]
        public required ProcedureReferenceDto Subject { get; set; }

        [JsonPropertyName("encounter")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public ProcedureReferenceDto? Encounter { get; set; }

        [JsonPropertyName("performedPeriod")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public ProcedurePeriodDto? PerformedPeriod { get; set; }

        [JsonPropertyName("reasonReference")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public List<ProcedureReferenceDto>? ReasonReference { get; set; }
    }
}