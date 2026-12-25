using System.Text.Json.Serialization;

namespace IntegracaoDadosSaude.Application.DTOs.Auditing
{
    public class AuditEventDto
    {
        [JsonPropertyName("resourceType")]
        public string ResourceType { get; set; } = "AuditEvent";

        [JsonPropertyName("id")]
        public required string Id { get; set; }

        [JsonPropertyName("type")]
        public required AuditEventCodingDto Type { get; set; }

        [JsonPropertyName("action")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Action { get; set; }

        [JsonPropertyName("recorded")]
        public DateTimeOffset Recorded { get; set; }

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
    }
}