using System.Text.Json.Serialization;

namespace IntegracaoDadosSaude.Application.DTOs.Organization
{
    public class OrganizationDto
    {
        [JsonPropertyName("resourceType")]
        public string ResourceType { get; set; } = "Organization";

        [JsonPropertyName("id")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Id { get; set; }

        [JsonPropertyName("identifier")]
        public List<IdentifierDto> Identifier { get; set; } = new();

        [JsonPropertyName("active")]
        public bool Active { get; set; } = true;

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;
    }
}
