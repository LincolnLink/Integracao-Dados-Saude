
using System.Text.Json.Serialization;

namespace IntegracaoDadosSaude.Application.DTOs.Clinical.Observation
{
    public class UpdateObservationDto : CreateObservationDto
    {
        [JsonPropertyName("id")]
        public string? Id { get; set; }
    }
}
