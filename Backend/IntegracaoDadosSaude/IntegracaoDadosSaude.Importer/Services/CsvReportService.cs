using System.Text;
using System.Text.RegularExpressions;
using IntegracaoDadosSaude.Application.DTOs.FhirValidation;
using IntegracaoDadosSaude.Importer.Configuration;
using Microsoft.Extensions.Options;

namespace IntegracaoDadosSaude.Importer.Services;

public sealed class CsvReportService(IOptions<ImportSettings> settings)
{
    // Para voltar ao relatório completo, troque false por true.
    private static readonly bool GerarDetalhes = false;
    private static readonly UTF8Encoding Utf8 = new(true);
    private static readonly Regex Entry = new(@"^Bundle\.entry\[([0-9]+)\]");
    private string _directory = "";
    private readonly List<string> _pending = [];
    private int _summaryRows;
    private int _resourceRows;

    public void Start()
    {
        _directory = Path.Combine(settings.Value.ReportDirectory,
            $"{DateTime.UtcNow:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}");
        Directory.CreateDirectory(_directory);
        _pending.Clear();
        _summaryRows = _resourceRows = 0;
        string avisos = GerarDetalhes ? "Avisos;" : "";
        Header("Resumo", $"Arquivo;Resultado;Originais;Mantidas;ForaEscopo;Erros;{avisos}Informacoes;DuracaoTotalMs;LeituraMs;PreparacaoMs;ValidacaoHttpMs;Sessao;Inseridos;Reutilizados;Rejeitados");
        Header("Recursos", "Arquivo;Tipo;Inseridos;Reutilizados;Resultado");
        if (GerarDetalhes)
        {
            Header("Ocorrencias", "Arquivo;Nivel;Local;IndiceOriginal;LinhaRecorte;ColunaRecorte;Mensagem");
            Header("Alteracoes", "Arquivo;IndiceOriginal;Tipo;Id;Operacao;Antes;Depois");
        }
    }

    // O Excel pode bloquear um CSV aberto. Só publicar após fechar todos os escritores.
    internal string Publish()
    {
        if (_summaryRows == 0)
            throw new InvalidOperationException("Lote sem linhas para publicar.");

        foreach (var file in _pending)
            File.Move(file, Path.ChangeExtension(file, null));

        Console.WriteLine($"[CSV] Resumo.csv: {_summaryRows} linha(s) | Recursos.csv: {_resourceRows} linha(s) de dados.");
        return _directory;
    }

    internal void Write(string file, string status, long elapsed, FhirPreparationResult? prepared,
        FhirValidationResultDto? result, string? failure,
        long? readMs, long? prepareMs, long? validationMs, string sessionState,
        int inserted = 0, int ignored = 0, int rejected = 0,
        IReadOnlyList<ImportCount>? counts = null)
    {
        using var summary = Append("Resumo");
        List<object?> fields = [file, status, prepared?.OriginalCount, prepared?.RetainedCount,
            prepared?.ExcludedCount, result?.Errors];
        if (GerarDetalhes) fields.Add(result?.Warnings);
        fields.AddRange([result?.Information, elapsed, readMs, prepareMs, validationMs,
            sessionState, inserted, ignored, rejected]);
        Row(summary, fields.ToArray());

        using var resources = Append("Recursos");
        if (counts is { Count: > 0 })
        {
            foreach (var count in counts)
                Row(resources, file, count.Type, count.Inserted, count.Ignored, status);
        }
        else
        {
            // Uma linha de situação por arquivo sem contagem por tipo.
            // Tipo vazio evita contabilizar o arquivo como recurso clínico.
            if (status == "SKIPPED")
                Row(resources, file, null, 0, 0, status);
            else
                Row(resources, file, null, null, null, status);
        }

        if (GerarDetalhes) WriteDetails(file, status, prepared, result, failure);
        _summaryRows++;
        _resourceRows += counts is { Count: > 0 } ? counts.Count : 1;
    }

    private void WriteDetails(string file, string status, FhirPreparationResult? prepared,
        FhirValidationResultDto? result, string? failure)
    {
        using var changes = Append("Alteracoes");
        using var issues = Append("Ocorrencias");

        if (prepared != null)
            foreach (var c in prepared.Changes)
                Row(changes, file, c.OriginalIndex, c.ResourceType, c.ResourceId,
                    c.Operation, c.Before, c.After);

        if (failure != null)
            Row(issues, file, status, null, null, null, null, failure);

        if (result != null && prepared != null)
        {
            foreach (var issue in result.Issues)
            {
                var match = Entry.Match(issue.Location);
                int? original = match.Success &&
                    int.TryParse(match.Groups[1].Value, out int index) &&
                    index < prepared.OriginalIndexes.Count ? prepared.OriginalIndexes[index] : null;

                Row(issues, file, issue.Level, issue.Location, original,
                    issue.Line, issue.Column, issue.Message);
            }
        }
    }

    private string PathFor(string name) => Path.Combine(_directory, name + ".csv.part");

    private void Header(string name, string header)
    {
        string file = PathFor(name);
        File.WriteAllText(file, header + Environment.NewLine, Utf8);
        _pending.Add(file);
    }

    private StreamWriter Append(string name) => new(PathFor(name), true, Utf8);

    private static void Row(TextWriter writer, params object?[] fields) =>
        writer.WriteLine(string.Join(";", fields.Select(Escape)));

    private static string Escape(object? value)
    {
        string text = (value?.ToString() ?? "").Replace('\r', ' ').Replace('\n', ' ').Trim();
        if (text.Length > 0 && "=+-@".Contains(text[0])) text = "'" + text;
        return "\"" + text.Replace("\"", "\"\"") + "\"";
    }
}
