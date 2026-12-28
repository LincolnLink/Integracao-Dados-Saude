namespace IntegracaoDadosSaude.Application.DTOs.FhirValidation;

public sealed record FhirValidationIssueDto(
    string Level, string Location, string Line, string Column, string Message);

public sealed class FhirValidationResultDto
{
    public IReadOnlyList<FhirValidationIssueDto> Issues { get; }
    public string? SessionId { get; }
    public int Errors { get; }
    public int Warnings { get; }
    public int Information { get; }
    public bool HasErrors => Errors > 0;

    internal FhirValidationResultDto(
        List<FhirValidationIssueDto> issues, string? sessionId)
    {
        Issues = issues.AsReadOnly();
        SessionId = sessionId;
        Errors = issues.Count(i => i.Level is "ERROR" or "FATAL");
        Warnings = issues.Count(i => i.Level == "WARNING");
        Information = issues.Count(i => i.Level is "INFORMATION" or "INFO");
    }
}