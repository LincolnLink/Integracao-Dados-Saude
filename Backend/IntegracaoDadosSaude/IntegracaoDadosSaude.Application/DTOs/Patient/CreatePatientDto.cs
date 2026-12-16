using System.Text.Json.Serialization;

namespace IntegracaoDadosSaude.Application.DTOs.Patient
{
    public class CreatePatientDto
    {
        [JsonPropertyName("resourceType")]
        public string ResourceType { get; set; } = "Patient";

        [JsonPropertyName("identifier")]
        public List<IdentifierDto> Identifier { get; set; } = new();

        [JsonPropertyName("active")]
        public bool? Active { get; set; }

        [JsonPropertyName("name")]
        public List<HumanNameDto> Name { get; set; } = new();

        [JsonPropertyName("gender")]
        public string? Gender { get; set; }

        [JsonPropertyName("birthDate")]
        public DateOnly? BirthDate { get; set; }
    }
}
