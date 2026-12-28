using IntegracaoDadosSaude.Application.DTOs.FhirValidation;

namespace IntegracaoDadosSaude.Application.Interfaces;

public interface IFhirValidationService
{
    Task<string> GetVersionAsync(CancellationToken cancellationToken = default);

    // Em caso de falha técnica, a chamada lança uma exceção. Nunca persistir nesse caso.
    Task<FhirValidationResultDto> ValidateAsync(
        string fileName, string fhirJson, string? sessionId = null,
        CancellationToken cancellationToken = default);
}
