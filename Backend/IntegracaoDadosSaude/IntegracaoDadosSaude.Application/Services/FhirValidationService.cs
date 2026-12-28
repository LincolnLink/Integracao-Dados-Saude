using System.Net.Http.Json;
using System.Text.Json;
using IntegracaoDadosSaude.Application.DTOs.FhirValidation;
using IntegracaoDadosSaude.Application.Interfaces;

namespace IntegracaoDadosSaude.Application.Services;

// Contrato do validator-wrapper. O chamador controla a sessão de cada lote.
public sealed class FhirValidationService : IFhirValidationService
{
    private readonly HttpClient _http;
    private readonly string _validate;
    private readonly string _version;

    public FhirValidationService(HttpClient http, string validateEndpoint = "validate",
        string versionEndpoint = "validator/version")
    {
        _http = http;
        _validate = LocalPath(validateEndpoint);
        _version = LocalPath(versionEndpoint);
    }

    private static string LocalPath(string path)
    {
        if (string.IsNullOrWhiteSpace(path) || path.StartsWith('/') ||
            path.Contains('\\') || !Uri.IsWellFormedUriString(path, UriKind.Relative))
            throw new ArgumentException("O caminho do validador deve ser relativo.");
        return path;
    }

    public async Task<string> GetVersionAsync(CancellationToken cancellationToken = default)
    {
        var result = await _http.GetFromJsonAsync<JsonElement>(_version, cancellationToken);
        return RequiredText(result, "validatorVersion");
    }

    public async Task<FhirValidationResultDto> ValidateAsync(
        string fileName, string fhirJson, string? sessionId = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);
        ArgumentException.ThrowIfNullOrWhiteSpace(fhirJson);

        var request = new
        {
            validationContext = new { sv = "4.0.1", txServer = (string?)null },
            filesToValidate = new[]
            {
                new { fileName, fileType = "json", fileContent = fhirJson }
            },
            sessionId
        };

        using var response = await _http.PostAsJsonAsync(_validate, request, cancellationToken);
        response.EnsureSuccessStatusCode();
        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        using var doc = await JsonDocument.ParseAsync(stream,
            new JsonDocumentOptions { AllowDuplicateProperties = false }, cancellationToken);
        JsonElement root = doc.RootElement;
        var outcomes = RequiredArray(root, "outcomes");
        if (outcomes.GetArrayLength() != 1)
            throw new InvalidDataException("Esperado um resultado para o único arquivo enviado.");

        var outcome = outcomes[0];
        var issues = RequiredArray(outcome, "issues");
        if (outcome.TryGetProperty("fileInfo", out var file) &&
            file.ValueKind == JsonValueKind.Object &&
            file.TryGetProperty("fileName", out var name) &&
            name.ValueKind == JsonValueKind.String && name.GetString() != fileName)
            throw new InvalidDataException("Resultado de outro arquivo.");

        var parsed = new List<FhirValidationIssueDto>(issues.GetArrayLength());
        foreach (var item in issues.EnumerateArray())
        {
            string level = RequiredText(item, "level").ToUpperInvariant();
            if (level is not ("ERROR" or "FATAL" or "WARNING" or "INFORMATION" or "INFO"))
                throw new InvalidDataException("Nível de ocorrência desconhecido.");

            parsed.Add(new FhirValidationIssueDto(level, Field(item, "location"),
                Field(item, "line"), Field(item, "col"), Field(item, "message")));
        }

        string? nextSession = root.TryGetProperty("sessionId", out var sid)
            && sid.ValueKind == JsonValueKind.String ? sid.GetString() : null;
        return new FhirValidationResultDto(parsed, nextSession);
    }

    private static JsonElement RequiredArray(JsonElement obj, string key)
    {
        if (obj.ValueKind == JsonValueKind.Object && obj.TryGetProperty(key, out var value)
            && value.ValueKind == JsonValueKind.Array) return value;
        throw new InvalidDataException($"Resposta sem lista válida em {key}.");
    }

    private static string RequiredText(JsonElement obj, string key)
    {
        if (obj.ValueKind == JsonValueKind.Object && obj.TryGetProperty(key, out var value)
            && value.ValueKind == JsonValueKind.String && !string.IsNullOrWhiteSpace(value.GetString()))
            return value.GetString()!;
        throw new InvalidDataException($"Resposta sem texto válido em {key}.");
    }

    private static string Field(JsonElement obj, string key) =>
        obj.TryGetProperty(key, out var value) ? value.ToString() : "";
}
