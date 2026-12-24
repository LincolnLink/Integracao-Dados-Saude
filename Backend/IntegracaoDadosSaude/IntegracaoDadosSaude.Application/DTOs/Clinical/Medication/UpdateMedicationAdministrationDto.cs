using System.Text.Json.Serialization;

namespace IntegracaoDadosSaude.Application.DTOs.Clinical.Medication
{
    public class UpdateMedicationAdministrationDto
        : CreateMedicationAdministrationDto
    {
        [JsonPropertyName("id")]
        public required string Id { get; set; }
    }
}