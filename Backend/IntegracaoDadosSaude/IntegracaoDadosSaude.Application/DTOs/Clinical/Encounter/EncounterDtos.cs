
using System.Text.Json.Serialization;

namespace IntegracaoDadosSaude.Application.DTOs.Encounter
{
    public class EncounterReferenceDto
    {
        [JsonPropertyName("reference")]
        public string Reference { get; set; } = string.Empty;
    }

    public class EncounterCodingDto
    {
        [JsonPropertyName("system")]
        public string? System { get; set; }

        [JsonPropertyName("code")]
        public string? Code { get; set; }

        [JsonPropertyName("display")]
        public string? Display { get; set; }
    }

    public class EncounterCodeableConceptDto
    {
        [JsonPropertyName("coding")]
        public List<EncounterCodingDto> Coding { get; set; } = new();

        [JsonPropertyName("text")]
        public string? Text { get; set; }
    }

    public class EncounterPeriodDto
    {
        [JsonPropertyName("start")]
        public DateTimeOffset? Start { get; set; }

        [JsonPropertyName("end")]
        public DateTimeOffset? End { get; set; }
    }

    public class EncounterParticipantDto
    {
        [JsonPropertyName("individual")]
        public EncounterReferenceDto? Individual { get; set; }

        [JsonPropertyName("period")]
        public EncounterPeriodDto? Period { get; set; }
    }

    public class EncounterHospitalizationDto
    {
        [JsonPropertyName("dischargeDisposition")]
        public EncounterCodeableConceptDto? DischargeDisposition
        { get; set; }
    }

    public class CreateEncounterDto
    {
        [JsonPropertyName("resourceType")]
        public string ResourceType { get; set; } = "Encounter";

        [JsonPropertyName("status")]
        public string Status { get; set; } = string.Empty;

        [JsonPropertyName("class")]
        public EncounterCodingDto Class { get; set; } = new();

        [JsonPropertyName("subject")]
        public EncounterReferenceDto Subject { get; set; } = new();

        [JsonPropertyName("serviceProvider")]
        public EncounterReferenceDto? ServiceProvider { get; set; }

        [JsonPropertyName("period")]
        public EncounterPeriodDto? Period { get; set; }

        [JsonPropertyName("type")]
        public List<EncounterCodeableConceptDto> Type
        { get; set; } = new();

        [JsonPropertyName("reasonCode")]
        public List<EncounterCodeableConceptDto> ReasonCode
        { get; set; } = new();

        [JsonPropertyName("participant")]
        public List<EncounterParticipantDto> Participant
        { get; set; } = new();

        [JsonPropertyName("hospitalization")]
        public EncounterHospitalizationDto? Hospitalization
        { get; set; }
    }

    public class EncounterDto : CreateEncounterDto
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;
    }

    public class UpdateEncounterDto : CreateEncounterDto
    {
        [JsonPropertyName("id")]
        public string? Id { get; set; }
    }
}
