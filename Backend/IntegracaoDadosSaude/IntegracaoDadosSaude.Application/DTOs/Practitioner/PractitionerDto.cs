
using System.Text.Json.Serialization;

namespace IntegracaoDadosSaude.Application.DTOs.Practitioner
{
    public class PractitionerDto : CreatePractitionerDto
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;
    }
}
