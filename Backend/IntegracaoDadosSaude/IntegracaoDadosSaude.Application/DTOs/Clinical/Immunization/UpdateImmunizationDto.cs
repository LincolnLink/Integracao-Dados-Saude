using System.Text.Json.Serialization;

namespace IntegracaoDadosSaude.Application.DTOs.Clinical.Immunization
{
    public class UpdateImmunizationDto : CreateImmunizationDto
    {
        [JsonPropertyName("id")]
        public required string Id { get; set; }
    }
}