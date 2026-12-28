using System.Text.Json;
using System.Text.Json.Nodes;

namespace IntegracaoDadosSaude.Importer.Services
{
    public sealed record PreparationChange(
        int OriginalIndex, string ResourceType, string ResourceId,
        string Operation, string Before, string After);

    public sealed record FhirPreparationResult(
        string PreparedJson,
        int OriginalCount,
        IReadOnlyList<int> OriginalIndexes,
        IReadOnlyList<PreparationChange> Changes)
    {
        public int RetainedCount => OriginalIndexes.Count;
        public int ExcludedCount => OriginalCount - RetainedCount;
    }

    // Recorte experimental dos Bundles transaction do Synthea.
    // A preparação é feita em memória e não representa aprovação pelo validador.
    public sealed class FhirPreparationService
    {
        private const string Loinc = "http://loinc.org";
        private const string Ucum = "http://unitsofmeasure.org";
        private const string Category = "http://terminology.hl7.org/CodeSystem/observation-category";
        private const string MaritalStatus = "http://terminology.hl7.org/CodeSystem/v3-MaritalStatus";
        private const string IdentifierType = "http://terminology.hl7.org/CodeSystem/v2-0203";

        private static readonly HashSet<string> SupportedTypes = new(StringComparer.Ordinal)
        {
            "Patient", "Organization", "Practitioner", "Encounter", "Observation",
            "Condition", "Procedure", "AllergyIntolerance", "Immunization",
            "MedicationRequest", "MedicationAdministration"
        };

        private static readonly HashSet<string> ExcludedPatientExtensions = new(StringComparer.Ordinal)
        {
            "http://hl7.org/fhir/us/core/StructureDefinition/us-core-race",
            "http://hl7.org/fhir/us/core/StructureDefinition/us-core-ethnicity",
            "http://hl7.org/fhir/us/core/StructureDefinition/us-core-birthsex",
            "http://synthetichealth.github.io/synthea/disability-adjusted-life-years",
            "http://synthetichealth.github.io/synthea/quality-adjusted-life-years"
        };

        public FhirPreparationResult Prepare(string sourceJson)
        {
            var options = new JsonDocumentOptions { AllowDuplicateProperties = false };
            if (JsonNode.Parse(sourceJson, documentOptions: options) is not JsonObject bundle ||
                Text(bundle, "resourceType") != "Bundle" ||
                Text(bundle, "type") != "transaction" ||
                bundle["entry"] is not JsonArray entries || entries.Count == 0)
            {
                throw new InvalidDataException("Esperado Bundle transaction com entradas do Synthea.");
            }

            int total = entries.Count;
            var indexes = new List<int>(total);
            var changes = new List<PreparationChange>();
            var excluded = new HashSet<string>(StringComparer.Ordinal);
            var fullUrls = new HashSet<string>(StringComparer.Ordinal);

            for (int i = 0; i < total; i++)
            {
                if (entries[i] is not JsonObject entry ||
                    entry["resource"] is not JsonObject resource)
                    throw new InvalidDataException($"entry[{i}].resource ausente ou inválido.");

                string type = Required(resource, "resourceType", i);
                string id = Required(resource, "id", i);
                string fullUrl = Required(entry, "fullUrl", i);
                if (!fullUrls.Add(fullUrl))
                    throw new InvalidDataException($"entry[{i}].fullUrl duplicado.");

                void Record(string operation, string before, string after) =>
                    changes.Add(new PreparationChange(i, type, id, operation, before, after));

                if (!SupportedTypes.Contains(type))
                {
                    excluded.Add(fullUrl);
                    excluded.Add($"{type}/{id}");
                    Record("Fora do recorte", type, "");
                    continue;
                }

                indexes.Add(i);
                if (type == "Patient") PreparePatient(resource, Record);
                if (type == "Observation")
                {
                    PrepareSyntheaPanelCategory(resource, fullUrl, entries, Record);
                    PrepareObservation(resource, Record);
                }
            }

            if (indexes.Count == 0)
                throw new InvalidDataException("Nenhum recurso do escopo do protótipo.");

            // A posição de cada item preparado remete ao índice do arquivo original.
            var retained = new JsonArray();
            foreach (int index in indexes)
            {
                var entry = entries[index]!;
                if (ReferencesExcludedEntry(entry, excluded))
                    throw new InvalidDataException($"entry[{index}] referencia um recurso excluído.");

                entries[index] = null;
                retained.Add(entry);
            }

            bundle["entry"] = retained;
            return new FhirPreparationResult(bundle.ToJsonString(), total,
                indexes.AsReadOnly(), changes.AsReadOnly());
        }

        private static void PreparePatient(JsonObject patient, Action<string, string, string> record)
        {
            foreach (var coding in Codings(patient, "maritalStatus"))
                AdjustDisplay(coding, record);

            foreach (var id in Objects(patient, "identifier"))
                foreach (var coding in Codings(id, "type"))
                    AdjustDisplay(coding, record);

            // A lista vale apenas para extension do Patient. Nunca retirar modifierExtension.
            if (patient["extension"] is not JsonArray extensions || extensions.Count == 0)
                return;

            for (int i = extensions.Count - 1; i >= 0; i--)
            {
                if (extensions[i] is JsonObject extension &&
                    Text(extension, "url") is string url && ExcludedPatientExtensions.Contains(url))
                {
                    record("Extensão fora do recorte", url, "");
                    extensions.RemoveAt(i);
                }
            }
            if (extensions.Count == 0) patient.Remove("extension");
        }

        // Regra local para a amostra Synthea R4 de setembro de 2019.
        // Fonte do mapeamento do painel 55405-5, observação 10230-1:
        // https://github.com/synthetichealth/synthea/blob/42693e94610b43d4e959ab3e10be95d5a28cf8c6/src/main/resources/modules/congestive_heart_failure.json#L474-L496
        // Aplica-se só ao recorte experimental. O código LAB isolado não determina
        // a categoria de cada observação em um laudo clínico genérico.
        private static void PrepareSyntheaPanelCategory(
            JsonObject observation, string fullUrl, JsonArray entries,
            Action<string, string, string> record)
        {
            const string labSystem = "http://terminology.hl7.org/CodeSystem/v2-0074";

            if (SingleCategory(observation) is not JsonObject coding ||
                Text(coding, "system") != Category || Text(coding, "code") != "vital-sign" ||
                Text(coding, "display") != "vital-sign" || coding.Count != 3 ||
                Text(observation, "status") != "final" || observation.ContainsKey("meta") ||
                observation.ContainsKey("modifierExtension") ||
                !HasLoinc(observation, "10230-1") || Codings(observation, "code").Count() != 1 ||
                !HasMeasurement(observation, "%") ||
                !fullUrl.StartsWith("urn:uuid:", StringComparison.Ordinal) ||
                fullUrl != "urn:uuid:" + Text(observation, "id"))
                return;

            // Consultar o Bundle completo antes de excluir os laudos do recorte.
            // Se houver múltiplos laudos ou valores conflitantes, deixar para revisão.
            var reports = entries.OfType<JsonObject>()
                .Select(e => e["resource"]).OfType<JsonObject>()
                .Where(r => Text(r, "resourceType") == "DiagnosticReport" &&
                    Objects(r, "result").Any(v => Text(v, "reference") == fullUrl))
                .Take(2).ToArray();
            if (reports.Length != 1) return;

            var report = reports[0];
            if (Text(report, "status") != "final" || report.ContainsKey("modifierExtension") ||
                report["result"] is not JsonArray { Count: 1 } ||
                SingleCategory(report) is not JsonObject lab ||
                Text(lab, "system") != labSystem || Text(lab, "code") != "LAB" ||
                !HasLoinc(report, "55405-5") || Codings(report, "code").Count() != 1 ||
                !SameReference("subject") || !SameReference("encounter") ||
                !SameTime("effectiveDateTime") || !SameTime("issued"))
                return;

            coding["code"] = "laboratory";
            coding["display"] = "Laboratory";
            record($"Categoria Synthea 55405-5 / 10230-1 | DiagnosticReport/{Text(report, "id")}",
                "vital-sign | vital-sign", "laboratory | Laboratory");

            bool SameReference(string key) =>
                observation[key] is JsonObject a && report[key] is JsonObject b &&
                Text(a, "reference") is string value && !string.IsNullOrWhiteSpace(value) &&
                value == Text(b, "reference");

            bool SameTime(string key) => Text(observation, key) is string value &&
                !string.IsNullOrWhiteSpace(value) && value == Text(report, key);
        }

        private static JsonObject? SingleCategory(JsonObject resource) =>
            resource["category"] is JsonArray { Count: 1 } categories &&
            categories[0] is JsonObject category && category.Count == 1 &&
            category["coding"] is JsonArray { Count: 1 } codings
                ? codings[0] as JsonObject : null;

        private static void PrepareObservation(JsonObject observation, Action<string, string, string> record)
        {
            var categories = Objects(observation, "category")
                .SelectMany(c => Objects(c, "coding")).ToList();
            foreach (var coding in categories)
                AdjustDisplay(coding, record);

            if (!categories.Any(c => Text(c, "system") == Category && Text(c, "code") == "vital-signs"))
                return;

            bool HasComponent(string code) => Objects(observation, "component")
                .Any(c => HasLoinc(c, code) && HasMeasurement(c, "mm[Hg]"));

            // Conservar códigos originais, componentes, unidades e valores medidos.
            void AddLoinc(string original, string additional)
            {
                if (HasLoinc(observation, additional)) return;

                observation["code"]!["coding"]!.AsArray().Add(new JsonObject
                {
                    ["system"] = Loinc,
                    ["code"] = additional
                });
                record("LOINC adicional", original, additional);
            }

            if (HasLoinc(observation, "55284-4") && HasComponent("8480-6") && HasComponent("8462-4"))
                AddLoinc("55284-4", "85354-9");

            if (HasLoinc(observation, "8331-1") && HasMeasurement(observation, "Cel"))
                AddLoinc("8331-1", "8310-5");
        }

        private static void AdjustDisplay(JsonObject coding, Action<string, string, string> record)
        {
            string? previous = Text(coding, "display");
            var display = (Text(coding, "system"), Text(coding, "code"), previous) switch
            {
                (Category, "vital-signs", "vital-signs") => "Vital Signs",
                (Category, "social-history", "social-history") => "Social History",
                (MaritalStatus, "M", "M") => "Married",
                (MaritalStatus, "S", "S") => "Never Married",
                (IdentifierType, "DL", "Driver's License") => "Driver's license number",
                _ => null
            };

            if (display is null) return;
            coding["display"] = display;
            record("Ajuste de display", previous!, display);
        }

        private static bool ReferencesExcludedEntry(JsonNode? node, HashSet<string> excluded)
        {
            if (node is JsonObject obj)
            {
                if (Text(obj, "reference") is string reference && excluded.Contains(reference))
                    return true;
                return obj.Any(pair => ReferencesExcludedEntry(pair.Value, excluded));
            }
            return node is JsonArray array && array.Any(item => ReferencesExcludedEntry(item, excluded));
        }

        private static bool HasMeasurement(JsonObject obj, string unit) =>
            obj["valueQuantity"] is JsonObject quantity &&
            Text(quantity, "system") == Ucum && Text(quantity, "code") == unit &&
            quantity["value"]?.GetValueKind() == JsonValueKind.Number;

        private static bool HasLoinc(JsonObject obj, string code) =>
            Codings(obj, "code").Any(c => Text(c, "system") == Loinc && Text(c, "code") == code);

        private static IEnumerable<JsonObject> Codings(JsonObject obj, string field) =>
            obj[field] is JsonObject concept ? Objects(concept, "coding") : [];

        private static IEnumerable<JsonObject> Objects(JsonObject obj, string field) =>
            obj[field] is JsonArray array ? array.OfType<JsonObject>() : [];

        private static string? Text(JsonObject obj, string key) =>
            obj[key] is JsonValue value && value.TryGetValue<string>(out var text) ? text : null;

        private static string Required(JsonObject obj, string key, int index)
        {
            string? value = Text(obj, key);
            if (string.IsNullOrWhiteSpace(value))
                throw new InvalidDataException($"Campo {key} ausente ou inválido em entry[{index}].");
            return value;
        }
    }
}
