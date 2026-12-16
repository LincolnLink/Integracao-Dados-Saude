using System.Text.Json.Serialization;

namespace IntegracaoDadosSaude.Application.DTOs.Patient
{
    public class UpdatePatientDto : CreatePatientDto
    {
        [JsonPropertyName("id")]
        public string? Id { get; set; }
    }
}
