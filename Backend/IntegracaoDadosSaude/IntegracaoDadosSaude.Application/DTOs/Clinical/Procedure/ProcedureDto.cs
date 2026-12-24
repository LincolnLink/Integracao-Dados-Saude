using System.Text.Json.Serialization;

namespace IntegracaoDadosSaude.Application.DTOs.Clinical.Procedure
{
    public class ProcedureDto : CreateProcedureDto
    {
        [JsonPropertyName("id")]
        [JsonPropertyOrder(-1)]
        public required string Id { get; set; }
    }
}