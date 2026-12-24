using System.Text.Json.Serialization;

namespace IntegracaoDadosSaude.Application.DTOs.Clinical.Immunization
{
    public class ImmunizationDto : CreateImmunizationDto
    {
        [JsonPropertyName("id")]
        [JsonPropertyOrder(-1)]
        public required string Id { get; set; }
    }
}