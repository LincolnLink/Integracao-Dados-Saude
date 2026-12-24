using System.Text.Json.Serialization;

namespace IntegracaoDadosSaude.Application.DTOs.Clinical.Medication
{
    public class MedicationAdministrationDto
        : CreateMedicationAdministrationDto
    {
        [JsonPropertyName("id")]
        [JsonPropertyOrder(-1)]
        public required string Id { get; set; }
    }
}