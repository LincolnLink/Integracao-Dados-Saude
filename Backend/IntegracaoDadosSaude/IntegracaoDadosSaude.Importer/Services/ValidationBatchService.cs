using System.Diagnostics;
using System.Text.Json;
using IntegracaoDadosSaude.Application.DTOs.FhirValidation;
using IntegracaoDadosSaude.Importer.Configuration;
using Microsoft.Extensions.Options;

namespace IntegracaoDadosSaude.Importer.Services;

public sealed class ValidationBatchService(
    IOptions<ImportSettings> settings,
    FileReaderService reader,
    FhirPreparationService preparer,
    FhirSessionManager validator,
    CsvReportService reports)
{
    public async Task<int> RunAsync(CancellationToken token)
    {
        Console.WriteLine($"Entrada: {reader.GetInputDirectory()}");
        var files = reader.GetJsonFiles().Take(settings.Value.MaxFiles).ToList();
        if (files.Count == 0)
        {
            Console.WriteLine("[AVISO] Nenhum JSON encontrado.");
            return 2;
        }

        Console.WriteLine($"Arquivos selecionados: {files.Count}");
        Console.WriteLine($"Relatórios: {reports.Start()}");
        var batchTime = Stopwatch.StartNew();
        int ok = 0, withErrors = 0, notValidated = 0;
        int errors = 0, warnings = 0, information = 0;

        foreach (string path in files)
        {
            token.ThrowIfCancellationRequested();
            string file = Path.GetFileName(path);
            Console.WriteLine($"Validando {file}...");
            var timer = Stopwatch.StartNew();
            FhirPreparationResult? prepared = null;
            FhirValidationResultDto? result = null;
            string? failure = null;
            string status;
            long? readMs = null, prepareMs = null, validationMs = null;
            string sessionState = "Sem envio";

            try
            {
                var phase = Stopwatch.StartNew();
                string json = await reader.ReadFileAsync(path, token);
                readMs = phase.ElapsedMilliseconds;
                phase.Restart();
                prepared = preparer.Prepare(json);
                prepareMs = phase.ElapsedMilliseconds;
                phase.Restart();
                try
                {
                    result = await validator.ValidateAsync(file, prepared.PreparedJson, token);
                }
                finally
                {
                    validationMs = phase.ElapsedMilliseconds;
                    sessionState = validator.LastState;
                }
                status = result.HasErrors ? "COM_ERROS" : "SEM_ERROS_DETECTADOS";
                if (result.HasErrors) withErrors++;
                else ok++;
                errors += result.Errors;
                warnings += result.Warnings;
                information += result.Information;
            }
            catch (Exception ex) when (!token.IsCancellationRequested &&
                ex is JsonException or InvalidDataException or IOException or UnauthorizedAccessException
                    or HttpRequestException or OperationCanceledException)
            {
                notValidated++;
                status = prepared == null ? "FALHA_PREPARACAO" : "INCONCLUSIVO";
                failure = ex switch
                {
                    JsonException j when prepared == null => $"JSON inválido na linha {(j.LineNumber ?? 0) + 1}.",
                    JsonException => "O validador devolveu um JSON inválido.",
                    InvalidDataException => ex.Message,
                    OperationCanceledException => "Tempo limite de validação excedido.",
                    HttpRequestException h when h.StatusCode.HasValue => $"HTTP {(int)h.StatusCode.Value}.",
                    HttpRequestException => "Falha de comunicação com o validador local.",
                    _ => $"Erro de leitura ou comunicação ({ex.GetType().Name})."
                };
            }

            timer.Stop();
            // Falhas ao gravar relatórios interrompem o lote para preservar a rastreabilidade.
            reports.Write(file, status, timer.ElapsedMilliseconds, prepared, result, failure,
                readMs, prepareMs, validationMs, sessionState);
            Console.WriteLine(result == null
                ? $"  [{status}] {failure}"
                : $"  [{status}] {prepared!.RetainedCount}/{prepared.OriginalCount} entradas | " +
                  $"Erros: {result.Errors} | Avisos: {result.Warnings} | Informações: {result.Information} " +
                  $"({timer.ElapsedMilliseconds} ms)");
            if (result != null)
                Console.WriteLine($"  {sessionState} | Leitura: {readMs} ms | Preparo: {prepareMs} ms | Validação HTTP: {validationMs} ms");
        }

        Console.WriteLine($"Tempo do lote com relatórios: {batchTime.Elapsed.TotalSeconds:F2} s");
        Console.WriteLine($"Sem erros detectados: {ok}/{files.Count} | Com erros: {withErrors} | " +
            $"Sem validação concluída: {notValidated}");
        Console.WriteLine($"Totais | Erros: {errors} | Avisos: {warnings} | Informações: {information}");
        return notValidated > 0 ? 2 : withErrors > 0 ? 1 : 0;
    }
}
