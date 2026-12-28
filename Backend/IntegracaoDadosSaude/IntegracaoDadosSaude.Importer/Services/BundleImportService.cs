using System.Data;
using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Nodes;
using IntegracaoDadosSaude.Application.DTOs.Clinical.Allergy;
using IntegracaoDadosSaude.Application.DTOs.Clinical.Condition;
using IntegracaoDadosSaude.Application.DTOs.Clinical.Immunization;
using IntegracaoDadosSaude.Application.DTOs.Clinical.Medication;
using IntegracaoDadosSaude.Application.DTOs.Clinical.Observation;
using IntegracaoDadosSaude.Application.DTOs.Clinical.Procedure;
using IntegracaoDadosSaude.Application.DTOs.Encounter;
using IntegracaoDadosSaude.Application.DTOs.ImportHistory;
using IntegracaoDadosSaude.Application.DTOs.Organization;
using IntegracaoDadosSaude.Application.DTOs.Patient;
using IntegracaoDadosSaude.Application.DTOs.Practitioner;
using IntegracaoDadosSaude.Application.Exceptions;
using IntegracaoDadosSaude.Application.Interfaces;
using IntegracaoDadosSaude.Application.Interfaces.Clinical;
using IntegracaoDadosSaude.Domain.Enums;
using IntegracaoDadosSaude.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace IntegracaoDadosSaude.Importer.Services;

internal sealed record ImportCount(string Type, int Inserted, int Ignored);

internal sealed class BundleImportService(
    AppDbContext db, IImportHistoryService history,
    IPatientService patients, IOrganizationService organizations,
    IPractitionerService practitioners, IEncounterService encounters,
    IConditionService conditions, IAllergyService allergies,
    IImmunizationService vaccinations, IProcedureService procedures,
    IObservationService observations, IMedicationRequestService requests,
    IMedicationAdministrationService administrations)
{
    private sealed record Entry(int Index, string Type, Guid Id, JsonObject Resource);

    // As referências são resolvidas independentemente da posição no JSON.
    private static readonly string[] Order =
    [
        "Patient", "Organization", "Practitioner", "Encounter", "Condition",
        "AllergyIntolerance", "Immunization", "Procedure", "Observation",
        "MedicationRequest", "MedicationAdministration"
    ];

    public async Task<List<ImportCount>> SaveApprovedAsync(FhirPreparationResult prepared,
        Guid historyId, Stopwatch timer, CancellationToken token)
    {
        var items = Index(prepared, out var references);
        var counts = new List<ImportCount>();
        // O escopo é exclusivo deste arquivo. Os SaveChanges dos serviços usam
        // a mesma conexão e só são confirmados junto com o status Completed.
        await using var transaction = await db.Database.BeginTransactionAsync(
            IsolationLevel.Serializable, token);

        foreach (var type in Order)
        {
            int inserted = 0, ignored = 0;
            foreach (var item in items.Where(x => x.Type == type))
            {
                token.ThrowIfCancellationRequested();
                try
                {
                    if (await ImportAsync(item, references)) inserted++;
                    else ignored++;
                    // Cada serviço já salvou suas alterações. Limitar o rastreamento
                    // evita reexaminar centenas de objetos a cada SaveChanges.
                    db.ChangeTracker.Clear();
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    throw new InvalidDataException(
                        $"entry[{item.Index}] {type} — {Explain(ex)}", ex);
                }
            }
            if (inserted + ignored > 0) counts.Add(new(type, inserted, ignored));
        }

        var finish = new FinishImportHistoryDto
        {
            Status = ImportStatus.Completed,
            DurationMs = timer.ElapsedMilliseconds,
            InsertedCount = counts.Sum(x => x.Inserted),
            IgnoredCount = counts.Sum(x => x.Ignored)
        };
        if (finish.InsertedCount + finish.IgnoredCount != prepared.RetainedCount)
            throw new InvalidDataException("A contagem difere do recorte validado.");

        token.ThrowIfCancellationRequested();
        await history.FinishAsync(historyId, finish);
        await transaction.CommitAsync(token);
        return counts;
    }

    private Task<bool> ImportAsync(Entry entry, IReadOnlyDictionary<string, Guid> references)
    {
        T Read<T>() where T : class => entry.Resource.Deserialize<T>()
            ?? throw new InvalidDataException("Recurso vazio.");

        return entry.Type switch
        {
            "Patient" => patients.ImportAsync(Read<PatientDto>()),
            "Organization" => organizations.ImportAsync(entry.Id, Read<CreateOrganizationDto>()),
            "Practitioner" => practitioners.ImportAsync(entry.Id, Read<CreatePractitionerDto>()),
            "Encounter" => encounters.ImportAsync(entry.Id, Read<CreateEncounterDto>()),
            "Condition" => conditions.ImportAsync(entry.Id, Read<CreateConditionDto>()),
            "AllergyIntolerance" => allergies.ImportAsync(entry.Id, Read<CreateAllergyIntoleranceDto>()),
            "Immunization" => vaccinations.ImportAsync(entry.Id, Read<CreateImmunizationDto>()),
            "Procedure" => procedures.ImportAsync(entry.Id, Read<CreateProcedureDto>()),
            "Observation" => observations.ImportAsync(Read<ObservationDto>(), references),
            "MedicationRequest" => requests.ImportAsync(Read<MedicationRequestDto>(), references),
            "MedicationAdministration" => administrations.ImportAsync(Read<MedicationAdministrationDto>(), references),
            _ => throw new InvalidDataException("Recurso sem serviço de importação.")
        };
    }

    private static List<Entry> Index(FhirPreparationResult prepared,
        out Dictionary<string, Guid> references)
    {
        // Trabalhar sobre uma cópia do JSON aprovado, sem alterar o arquivo ou o hash.
        var entries = JsonNode.Parse(prepared.PreparedJson)!["entry"]!.AsArray();
        var items = new List<Entry>(entries.Count);
        var aliases = new Dictionary<string, string>(StringComparer.Ordinal);
        references = new(StringComparer.Ordinal);
        for (int i = 0; i < entries.Count; i++)
        {
            var index = prepared.OriginalIndexes[i];
            var resource = entries[i]!["resource"]!.AsObject();
            var type = resource["resourceType"]!.GetValue<string>();
            if (!Order.Contains(type) ||
                !Guid.TryParseExact(resource["id"]!.GetValue<string>(), "D", out var id) ||
                id == Guid.Empty)
                throw new InvalidDataException($"entry[{index}] — tipo ou UUID inválido.");

            var full = entries[i]!["fullUrl"]!.GetValue<string>();
            var relative = $"{type}/{id:D}";
            if (!full.Equals($"urn:uuid:{id:D}", StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException($"entry[{index}] {type} — fullUrl não corresponde ao UUID.");
            if (!aliases.TryAdd(full, relative) || !aliases.TryAdd(relative, relative))
                throw new InvalidDataException($"entry[{index}] {type} — chave repetida no Bundle.");
            references.Add($"{type}|{relative}", id);
            items.Add(new(index, type, id, resource));
        }

        if (items.Count(x => x.Type == "Patient") != 1)
            throw new InvalidDataException("Esperado um único Patient por Bundle Synthea.");

        foreach (var item in items)
            Resolve(item.Resource, aliases, item.Index);
        return items;
    }

    private static void Resolve(JsonNode? node, Dictionary<string, string> aliases, int index)
    {
        if (node is JsonArray list)
        {
            foreach (var child in list) Resolve(child, aliases, index);
        }
        else if (node is JsonObject obj)
        {
            if (obj.TryGetPropertyValue("reference", out var value))
            {
                if (value is not JsonValue v || !v.TryGetValue<string>(out var key) ||
                    !aliases.TryGetValue(key, out var relative))
                    throw new InvalidDataException($"entry[{index}] — referência ausente no recorte.");
                obj["reference"] = relative;
            }
            foreach (var field in obj) Resolve(field.Value, aliases, index);
        }
    }

    private static string Explain(Exception ex) => ex switch
    {
        JsonException j => $"Campo incompatível com o DTO ({j.Path}).",
        FluentValidation.ValidationException v => string.Join(" ", v.Errors.Select(e => e.ErrorMessage)),
        InvalidDataException or ArgumentException or ConflictException => ex.Message,
        DbUpdateException => "O banco recusou a gravação. Confira limites, índices e chaves estrangeiras.",
        _ => $"Falha de persistência ({ex.GetType().Name})."
    };
}
