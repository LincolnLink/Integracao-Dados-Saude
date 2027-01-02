namespace IntegracaoDadosSaude.Domain.Interfaces;

// Apenas identificadores e metadados técnicos. Nunca enviar o corpo ou a URL completa.
public sealed record ApiOperation(
    string RequestId, string ResourceType, string Method, int StatusCode,
    Guid? ResourceId, Guid? PatientFilter, Guid? EncounterFilter,
    bool Authenticated, Guid? ActorUserId, string? ActorRole, Guid? PractitionerId);

public interface IApiAuditWriter
{
    Task WriteAsync(ApiOperation operation, CancellationToken cancellationToken);
}
