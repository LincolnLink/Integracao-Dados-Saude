
using System.Text.Json.Serialization;

namespace IntegracaoDadosSaude.Application.DTOs.Practitioner
{
    public class CreatePractitionerDto
    {
        [JsonPropertyName("resourceType")]
        public string ResourceType { get; set; } = "Practitioner";

        [JsonPropertyName("identifier")]
        public List<PractitionerIdentifierDto> Identifier { get; set; } = new();

        [JsonPropertyName("active")]
        public bool? Active { get; set; }

        [JsonPropertyName("name")]
        public List<PractitionerNameDto> Name { get; set; } = new();

        [JsonPropertyName("telecom")]
        public List<PractitionerTelecomDto> Telecom { get; set; } = new();

        [JsonPropertyName("address")]
        public List<PractitionerAddressDto> Address { get; set; } = new();

        [JsonPropertyName("gender")]
        public string? Gender { get; set; }
    }
}
