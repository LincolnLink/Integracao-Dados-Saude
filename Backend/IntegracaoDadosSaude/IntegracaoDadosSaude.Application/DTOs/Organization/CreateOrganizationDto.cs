using System.Text.Json.Serialization;

namespace IntegracaoDadosSaude.Application.DTOs.Organization
{
    public class CreateOrganizationDto
    {
        [JsonPropertyName("resourceType")]
        public string ResourceType { get; set; } = "Organization";

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("active")]
        public bool Active { get; set; } = true;

        [JsonPropertyName("identifier")]
        public List<IdentifierDto> Identifier { get; set; } = new();

        [JsonPropertyName("type")]
        public List<OrganizationTypeDto> Type { get; set; } = new();

        [JsonPropertyName("address")]
        public List<OrganizationAddressDto> Address { get; set; } = new();

        [JsonPropertyName("telecom")]
        public List<OrganizationTelecomDto> Telecom { get; set; } = new();

    }
}
