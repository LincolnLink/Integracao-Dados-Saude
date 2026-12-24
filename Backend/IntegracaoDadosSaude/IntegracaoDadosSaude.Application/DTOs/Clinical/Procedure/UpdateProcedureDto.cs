using System.Text.Json.Serialization;

namespace IntegracaoDadosSaude.Application.DTOs.Clinical.Procedure
{
    public class UpdateProcedureDto : CreateProcedureDto
    {
        [JsonPropertyName("id")]
        public required string Id { get; set; }
    }
}