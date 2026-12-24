
using System.Text.Json.Serialization;

namespace IntegracaoDadosSaude.Application.DTOs.Clinical.Condition
{
    public class UpdateConditionDto : CreateConditionDto
    {
        [JsonPropertyName("id")]
        public string? Id { get; set; }
    }
}
