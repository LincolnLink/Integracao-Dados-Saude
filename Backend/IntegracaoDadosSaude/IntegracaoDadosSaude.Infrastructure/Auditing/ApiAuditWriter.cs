using IntegracaoDadosSaude.Domain.Entities;
using IntegracaoDadosSaude.Domain.Entities.Auditing;
using IntegracaoDadosSaude.Domain.Interfaces;
using IntegracaoDadosSaude.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace IntegracaoDadosSaude.Infrastructure.Auditing;

public sealed class ApiAuditWriter(AppDbContext db) : IApiAuditWriter
{
    private sealed record Target(Guid? PatientId, Guid? OrganizationId);

    public async Task WriteAsync(ApiOperation op, CancellationToken cancellationToken)
    {
        // Contexto exclusivo da auditoria. Nenhuma alteração clínica pendente é salva aqui.
        var target = await ResolveAsync(op, cancellationToken);
        var practitioner = op.PractitionerId;
        if (practitioner.HasValue && !await db.Practitioners.AnyAsync(
            p => p.Id == practitioner.Value, cancellationToken))
            practitioner = null;

        var now = DateTimeOffset.UtcNow;
        var ok = op.StatusCode is >= 200 and < 300;
        var denied = op.StatusCode is 401 or 403;
        var log = new AccessLog
        {
            RequestId = op.RequestId,
            OccurredAt = now,
            ActorUserId = op.ActorUserId,
            ActorRole = op.ActorRole,
            PractitionerId = practitioner,
            PatientId = target?.PatientId,
            OrganizationId = target?.OrganizationId,
            Action = op.Method,
            ResourceType = op.ResourceType,
            ResourceId = op.ResourceId,
            Outcome = ok ? "success" : denied ? "denied" : "error"
        };

        var audit = new AuditEvent
        {
            RequestId = op.RequestId,
            Recorded = now,
            TypeSystem = "http://terminology.hl7.org/CodeSystem/audit-event-type",
            TypeCode = "rest",
            TypeDisplay = "RESTful Operation",
            Action = op.Method switch
            {
                "GET" or "HEAD" => "R", "POST" => "C",
                "PUT" or "PATCH" => "U", "DELETE" => "D", _ => "E"
            },
            Outcome = ok ? "0" : op.StatusCode >= 500 ? "8" : "4",
            SourceObserverReference = "Device/integracao-dados-saude-api",
            Agents =
            {
                new AuditEventAgent
                {
                    Requestor = true,
                    WhoReference = practitioner is Guid id ? $"Practitioner/{id:D}" : null,
                    AltId = op.ActorUserId?.ToString("D"),
                    Name = op.Authenticated ? "Usuário autenticado" : "Solicitante não autenticado"
                }
            },
            Entities =
            {
                new AuditEventEntity
                {
                    WhatReference = op.ResourceId is Guid resource ? $"{op.ResourceType}/{resource:D}" : null,
                    Name = op.ResourceType,
                    Description = $"{op.Method} HTTP {op.StatusCode}"
                }
            }
        };
        if (op.EncounterFilter is Guid encounter)
            audit.Entities.Add(new AuditEventEntity { WhatReference = $"Encounter/{encounter:D}" });
        if (op.PatientFilter is Guid patient)
            audit.Entities.Add(new AuditEventEntity { WhatReference = $"Patient/{patient:D}" });

        // O EF usa uma transação para gravar o par, o agente e as entidades juntos.
        db.AccessLogs.Add(log);
        db.AuditEvents.Add(audit);
        await db.SaveChangesAsync(cancellationToken);
    }

    // Só gravar FKs existentes. O alvo de uma tentativa frustrada permanece em ResourceId/Entity.
    private async Task<Target?> ResolveAsync(ApiOperation op, CancellationToken token)
    {
        if (op.PatientFilter is Guid patient)
            return await db.Patients.Where(p => p.Id == patient)
                .Select(p => new Target(p.Id, null)).SingleOrDefaultAsync(token);

        if (op.EncounterFilter is Guid encounter)
            return await db.Encounters.Where(e => e.Id == encounter)
                .Select(e => new Target(e.PatientId, e.OrganizationId)).SingleOrDefaultAsync(token);

        if (op.ResourceId is not Guid id) return null;

        IQueryable<Target>? query = op.ResourceType switch
        {
            "Patient" => db.Patients.Where(x => x.Id == id).Select(x => new Target(x.Id, null)),
            "Organization" => db.Organizations.Where(x => x.Id == id).Select(x => new Target(null, x.Id)),
            "Encounter" => db.Encounters.Where(x => x.Id == id).Select(x => new Target(x.PatientId, x.OrganizationId)),
            "AllergyIntolerance" => db.AllergyIntolerances.Where(x => x.Id == id).Select(x => new Target(x.PatientId, null)),
            "Condition" => db.Conditions.Where(x => x.Id == id)
                .Select(x => new Target(x.PatientId, x.Encounter == null ? null : x.Encounter.OrganizationId)),
            "Observation" => db.Observations.Where(x => x.Id == id)
                .Select(x => new Target(x.PatientId, x.Encounter == null ? null : x.Encounter.OrganizationId)),
            "Procedure" => db.Procedures.Where(x => x.Id == id)
                .Select(x => new Target(x.PatientId, x.Encounter == null ? null : x.Encounter.OrganizationId)),
            "MedicationRequest" => db.MedicationRequests.Where(x => x.Id == id)
                .Select(x => new Target(x.PatientId, x.Encounter == null ? null : x.Encounter.OrganizationId)),
            "MedicationAdministration" => db.MedicationAdministrations.Where(x => x.Id == id)
                .Select(x => new Target(x.PatientId, x.Encounter == null ? null : x.Encounter.OrganizationId)),
            "Immunization" => db.Immunizations.Where(x => x.Id == id)
                .Select(x => new Target(x.PatientId, x.Encounter == null ? null : x.Encounter.OrganizationId)),
            _ => null
        };
        return query == null ? null : await query.SingleOrDefaultAsync(token);
    }
}
