using System.Text.Json.Serialization;

namespace IntegracaoDadosSaude.Application.DTOs.Auditing
{
    public class CreateAuditEventDto
    {
        [JsonPropertyName("resourceType")]
        public string ResourceType { get; set; } = "AuditEvent";

        [JsonPropertyName("type")]
        public required AuditEventCodingDto Type { get; set; }

        [JsonPropertyName("action")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Action { get; set; }

        [JsonPropertyName("outcome")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Outcome { get; set; }

        [JsonPropertyName("agent")]
        public required List<AuditEventAgentDto> Agent { get; set; }

        [JsonPropertyName("source")]
        public required AuditEventSourceDto Source { get; set; }

        [JsonPropertyName("entity")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public List<AuditEventEntityDto>? Entity { get; set; }

        [JsonIgnore]
        public string RequestId { get; set; } = string.Empty;
    }
}