
using System.Text.Json.Serialization;

namespace IntegracaoDadosSaude.Application.DTOs.Practitioner
{
    public class UpdatePractitionerDto : CreatePractitionerDto
    {
        [JsonPropertyName("id")]
        public string? Id { get; set; }
    }
}
