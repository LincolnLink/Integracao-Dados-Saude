using System.Text;
using System.Text.RegularExpressions;
using IntegracaoDadosSaude.Application.DTOs.FhirValidation;
using IntegracaoDadosSaude.Importer.Configuration;
using Microsoft.Extensions.Options;

namespace IntegracaoDadosSaude.Importer.Services;

public sealed class CsvReportService(IOptions<ImportSettings> settings)
{
    private static readonly UTF8Encoding Utf8 = new(true);
    private static readonly Regex Entry = new(@"^Bundle\.entry\[([0-9]+)\]");
    private string _directory = "";

    public string Start()
    {
        _directory = Path.Combine(settings.Value.ReportDirectory,
            $"{DateTime.UtcNow:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}");
        Directory.CreateDirectory(_directory);
        Header("Resumo", "Arquivo;Resultado;Originais;Mantidas;ForaEscopo;Erros;Informacoes;DuracaoTotalMs;LeituraMs;PreparacaoMs;ValidacaoHttpMs;Sessao;Inseridos;Reutilizados;Rejeitados");
        Header("Recursos", "Arquivo;Tipo;Inseridos;Reutilizados");
        //Header("Ocorrencias", "Arquivo;Nivel;Local;IndiceOriginal;LinhaRecorte;ColunaRecorte;Mensagem");
        //Header("Alteracoes", "Arquivo;IndiceOriginal;Tipo;Id;Operacao;Antes;Depois");
        return _directory;
    }

    public void Write(string file, string status, long elapsed, FhirPreparationResult? prepared,
        FhirValidationResultDto? result, string? failure,
        long? readMs, long? prepareMs, long? validationMs, string sessionState,
        int inserted = 0, int ignored = 0, int rejected = 0)
    {
        //using var changes = Append("Alteracoes");
        //using var issues = Append("Ocorrencias");
        using var summary = Append("Resumo");

        //if (prepared != null)
        //    foreach (var c in prepared.Changes)
        //        Row(changes, file, c.OriginalIndex, c.ResourceType, c.ResourceId,
        //            c.Operation, c.Before, c.After);

        //if (failure != null)
        //    Row(issues, file, status, null, null, null, null, failure);

        //if (result != null && prepared != null)
        //{
        //    foreach (var issue in result.Issues)
        //    {
        //        var match = Entry.Match(issue.Location);
        //        int? original = match.Success &&
        //            int.TryParse(match.Groups[1].Value, out int index) &&
        //            index < prepared.OriginalIndexes.Count ? prepared.OriginalIndexes[index] : null;

        //        Row(issues, file, issue.Level, issue.Location, original,
        //            issue.Line, issue.Column, issue.Message);
        //    }
        //}

        // Deixar as contagens vazias quando a validação não foi concluída!result?.Warnings
        Row(summary, file, status, prepared?.OriginalCount, prepared?.RetainedCount,
            prepared?.ExcludedCount, result?.Errors, result?.Information, elapsed,
            readMs, prepareMs, validationMs, sessionState, inserted, ignored, rejected);
    }

    internal void WriteCounts(string file, IEnumerable<ImportCount> counts)
    {
        using var resources = Append("Recursos");
        foreach (var count in counts)
            Row(resources, file, count.Type, count.Inserted, count.Ignored);
    }

    private string PathFor(string name) => Path.Combine(_directory, name + ".csv");

    private void Header(string name, string header) =>
        File.WriteAllText(PathFor(name), header + Environment.NewLine, Utf8);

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
