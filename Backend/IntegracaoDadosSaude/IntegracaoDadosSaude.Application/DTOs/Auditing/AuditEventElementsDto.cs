using System.Text.Json.Serialization;

namespace IntegracaoDadosSaude.Application.DTOs.Auditing
{
    public class AuditEventCodingDto
    {
        [JsonPropertyName("system")]
        public required string System { get; set; }

        [JsonPropertyName("code")]
        public required string Code { get; set; }

        [JsonPropertyName("display")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Display { get; set; }
    }

    public class AuditEventCodeableConceptDto
    {
        [JsonPropertyName("coding")]
        public required List<AuditEventCodingDto> Coding { get; set; }
    }

    public class AuditEventReferenceDto
    {
        [JsonPropertyName("reference")]
        public required string Reference { get; set; }
    }

    public class AuditEventAgentDto
    {
        [JsonPropertyName("type")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public AuditEventCodeableConceptDto? Type { get; set; }

        [JsonPropertyName("who")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public AuditEventReferenceDto? Who { get; set; }

        [JsonPropertyName("altId")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? AltId { get; set; }

        [JsonPropertyName("name")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Name { get; set; }

        [JsonPropertyName("requestor")]
        [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
        public required bool Requestor { get; set; }
    }

    public class AuditEventSourceDto
    {
        [JsonPropertyName("site")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Site { get; set; }

        [JsonPropertyName("observer")]
        public required AuditEventReferenceDto Observer { get; set; }
    }

    public class AuditEventEntityDto
    {
        [JsonPropertyName("what")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public AuditEventReferenceDto? What { get; set; }

        [JsonPropertyName("name")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Name { get; set; }

        [JsonPropertyName("description")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Description { get; set; }
    }
}