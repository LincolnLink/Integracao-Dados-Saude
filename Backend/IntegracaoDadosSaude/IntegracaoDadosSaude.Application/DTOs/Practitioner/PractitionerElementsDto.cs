
using System.Text.Json.Serialization;

namespace IntegracaoDadosSaude.Application.DTOs.Practitioner
{
    public class PractitionerNameDto
    {
        [JsonPropertyName("use")]
        public string? Use { get; set; }

        [JsonPropertyName("text")]
        public string? Text { get; set; }

        [JsonPropertyName("family")]
        public string? Family { get; set; }

        [JsonPropertyName("given")]
        public List<string> Given { get; set; } = new();

        [JsonPropertyName("prefix")]
        public List<string> Prefix { get; set; } = new();

        [JsonPropertyName("suffix")]
        public List<string> Suffix { get; set; } = new();
    }

    public class PractitionerIdentifierDto
    {
        [JsonPropertyName("system")]
        public string? System { get; set; }

        [JsonPropertyName("value")]
        public string? Value { get; set; }
    }

    public class PractitionerTelecomDto
    {
        [JsonPropertyName("system")]
        public string? System { get; set; }

        [JsonPropertyName("value")]
        public string? Value { get; set; }

        [JsonPropertyName("use")]
        public string? Use { get; set; }
    }

    public class PractitionerAddressDto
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
}
