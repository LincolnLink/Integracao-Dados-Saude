using System.Text.Json.Serialization;

namespace IntegracaoDadosSaude.Application.DTOs.Patient
{
    public class PatientDto : CreatePatientDto
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;
    }
}
