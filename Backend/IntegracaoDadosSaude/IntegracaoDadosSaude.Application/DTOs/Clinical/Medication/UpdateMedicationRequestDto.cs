using System.Text.Json.Serialization;

namespace IntegracaoDadosSaude.Application.DTOs.Clinical.Medication
{
    public class UpdateMedicationRequestDto : CreateMedicationRequestDto
    {
        [JsonPropertyName("id")]
        public required string Id { get; set; }
    }
}