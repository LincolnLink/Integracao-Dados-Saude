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


        [JsonPropertyName("type")]
        public List<OrganizationTypeDto> Type { get; set; } = new();

        [JsonPropertyName("address")]
        public List<OrganizationAddressDto> Address { get; set; } = new();

        [JsonPropertyName("telecom")]
        public List<OrganizationTelecomDto> Telecom { get; set; } = new();

    }
}
