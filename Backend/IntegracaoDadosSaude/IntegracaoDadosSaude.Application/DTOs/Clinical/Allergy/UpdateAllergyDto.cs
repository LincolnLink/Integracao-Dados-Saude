
using System.Text.Json.Serialization;

namespace IntegracaoDadosSaude.Application.DTOs.Clinical.Allergy
{
    public class UpdateAllergyDto : CreateAllergyIntoleranceDto
    {
        [JsonPropertyName("id")]
        public string? Id { get; set; }
    }
}
