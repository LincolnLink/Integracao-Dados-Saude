
using System.Text.Json.Serialization;

namespace IntegracaoDadosSaude.Application.DTOs.Organization
{
    public class OrganizationCodingDto
    {
        [JsonPropertyName("system")]
        public string? System { get; set; }

        [JsonPropertyName("code")]
        public string? Code { get; set; }

        [JsonPropertyName("display")]
        public string? Display { get; set; }
    }

    public class OrganizationTypeDto
    {
        [JsonPropertyName("coding")]
        public List<OrganizationCodingDto> Coding { get; set; } = new();

        [JsonPropertyName("text")]
        public string? Text { get; set; }
    }

    public class OrganizationAddressDto
    {
        [JsonPropertyName("line")]
        public List<string> Line { get; set; } = new();

        [JsonPropertyName("city")]
        public string? City { get; set; }

        [JsonPropertyName("state")]
        public string? State { get; set; }

        [JsonPropertyName("postalCode")]
        public string? PostalCode { get; set; }

        [JsonPropertyName("country")]
        public string? Country { get; set; }
    }

    public class OrganizationTelecomDto
    {
        [JsonPropertyName("system")]
        public string? System { get; set; }

        [JsonPropertyName("value")]
        public string? Value { get; set; }

        [JsonPropertyName("use")]
        public string? Use { get; set; }
    }
}
