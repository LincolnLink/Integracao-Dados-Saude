using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using IntegracaoDadosSaude.Application.DTOs.FhirValidation;
using IntegracaoDadosSaude.Application.DTOs.ImportHistory;
using IntegracaoDadosSaude.Application.Interfaces;
using IntegracaoDadosSaude.Domain.Enums;
using IntegracaoDadosSaude.Importer.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace IntegracaoDadosSaude.Importer.Services;

public sealed class ValidationBatchService(
    IOptions<ImportSettings> settings,
    FileReaderService reader,
    FhirPreparationService preparer,
    FhirSessionManager validator,
    CsvReportService reports,
    IServiceScopeFactory scopes)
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

        Guid executionId = Guid.NewGuid();
        Console.WriteLine($"ExecutionId: {executionId}");
        Console.WriteLine($"Arquivos selecionados: {files.Count}");
        var batchTime = Stopwatch.StartNew();
        reports.Start();
        Console.WriteLine("[CSV] Aguarde a conclusão do lote para abrir os relatórios.");
        int exitCode = await ProcessFilesAsync(files, executionId, token);
        string folder = reports.Publish();
        Console.WriteLine($"Relatórios: {folder}");
        Console.WriteLine($"Tempo do lote com relatórios: {batchTime.Elapsed.TotalSeconds:F2} s");
        return exitCode;
    }

    private async Task<int> ProcessFilesAsync(IReadOnlyList<string> files, Guid executionId, CancellationToken token)
    {
        int ok = 0, withErrors = 0, notValidated = 0, skipped = 0;
        int errors = 0, warnings = 0, information = 0;

        foreach (string path in files)
        {
            token.ThrowIfCancellationRequested();
            string file = Path.GetFileName(path);
            Console.WriteLine($"Processando {file}...");
            var timer = Stopwatch.StartNew();

            // Escopo do histórico inicial. A sessão Java e os CSVs continuam no escopo do lote.
            await using var scope = scopes.CreateAsyncScope();
            var history = scope.ServiceProvider.GetRequiredService<IImportHistoryService>();
            var start = new StartImportHistoryDto { ExecutionId = executionId, FileName = file };
            string? json = null;
            string? failure = null;
            var readTimer = Stopwatch.StartNew();
            try
            {
                // Calcular sobre os mesmos bytes usados na validação, antes de qualquer ajuste.
                byte[] bytes = await File.ReadAllBytesAsync(path, token);
                start.FileHash = Convert.ToHexStringLower(SHA256.HashData(bytes));
                using var stream = new MemoryStream(bytes, writable: false);
                using var text = new StreamReader(stream, new UTF8Encoding(false, true),
                    detectEncodingFromByteOrderMarks: true);
                json = await text.ReadToEndAsync(token);
                start.SourceBundleId = ReadBundleId(json);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or DecoderFallbackException)
            {
                failure = $"Não foi possível ler o arquivo ({ex.GetType().Name}).";
            }
            readTimer.Stop();
            long readMs = readTimer.ElapsedMilliseconds;
            token.ThrowIfCancellationRequested();

            Guid historyId;
            try
            {
                // Somente uma importação clínica concluída pode impedir o processamento.
                if (start.FileHash is string hash && await history.HasCompletedImportAsync(hash))
                {
                    await history.RegisterSkippedAsync(start, timer.ElapsedMilliseconds);
                    skipped++;
                    Console.WriteLine("  [Skipped] Mesmo conteúdo já importado com sucesso.");
                    reports.Write(file, "SKIPPED", timer.ElapsedMilliseconds, null, null, null,
                        readMs, null, null, "Sem envio");
                    continue;
                }
                historyId = await history.StartAsync(start);
            }
            catch (Exception ex) when (!token.IsCancellationRequested && ex is not IOException and not UnauthorizedAccessException)
            {
                string message = $"Falha ao iniciar o histórico de {file} ({ex.GetType().Name}).";
                Console.WriteLine($"[ERRO] {message}");
                reports.Write(file, "FALHA_HISTORICO", timer.ElapsedMilliseconds, null, null, message,
                    readMs, null, null, "Sem envio");
                return 2;
            }

            FhirPreparationResult? prepared = null;
            FhirValidationResultDto? result = null;
            string status = "FALHA_LEITURA";
            long? prepareMs = null, validationMs = null;
            string sessionState = "Sem envio";
            bool cancelled = false;
            try
            {
                if (json != null && failure == null)
                {
                    token.ThrowIfCancellationRequested();
                    var phase = Stopwatch.StartNew();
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
                    if (result.HasErrors)
                        failure = $"Validação FHIR com {result.Errors} erro(s).";
                }
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested)
            {
                cancelled = true;
                status = "CANCELADO";
                failure = "Validação cancelada pelo operador.";
            }
            catch (Exception ex)
            {
                status = prepared == null ? "FALHA_PREPARACAO" : "INCONCLUSIVO";
                failure = ex switch
                {
                    JsonException j when prepared == null => $"JSON inválido na linha {(j.LineNumber ?? 0) + 1}.",
                    JsonException => "O validador devolveu um JSON inválido.",
                    InvalidDataException => "Estrutura de dados inválida no preparo ou na validação.",
                    OperationCanceledException => "Tempo limite de validação excedido.",
                    HttpRequestException h when h.StatusCode.HasValue => $"HTTP {(int)h.StatusCode.Value}.",
                    HttpRequestException => "Falha de comunicação com o validador local.",
                    _ => $"Falha durante a validação ({ex.GetType().Name})."
                };
            }

            List<ImportCount>? counts = null;
            if (result is { HasErrors: false } && failure == null && prepared != null)
            {
                try
                {
                    // O histórico inicial já está salvo fora da transação clínica.
                    await using var clinical = scopes.CreateAsyncScope();
                    var importer = clinical.ServiceProvider.GetRequiredService<BundleImportService>();
                    counts = await importer.SaveApprovedAsync(prepared, historyId, timer, token);
                    status = "COMPLETED";
                }
                catch (OperationCanceledException) when (token.IsCancellationRequested)
                {
                    cancelled = true;
                    status = "CANCELADO";
                    failure = "Importação cancelada pelo operador.";
                }
                catch (Exception ex)
                {
                    status = "FALHA_PERSISTENCIA";
                    failure = ex is InvalidDataException ? ex.Message :
                        $"Falha na transação ({ex.GetType().Name}). Confira o histórico.";
                }
            }

            timer.Stop();
            bool approved = counts != null;
            int inserted = counts?.Sum(c => c.Inserted) ?? 0;
            int ignored = counts?.Sum(c => c.Ignored) ?? 0;
            int rejected = approved ? 0 : prepared?.RetainedCount ?? 0;
            if (!approved)
            {
                // Após rollback, um contexto limpo impede salvar alterações pendentes
                // ou sobrescrever um Completed caso a confirmação tenha sido ambígua.
                try
                {
                    await using var recovery = scopes.CreateAsyncScope();
                    await recovery.ServiceProvider.GetRequiredService<IImportHistoryService>()
                        .FinishAsync(historyId, new FinishImportHistoryDto
                        {
                            Status = ImportStatus.Failed,
                            DurationMs = timer.ElapsedMilliseconds,
                            RejectedCount = rejected,
                            ErrorMessage = failure ?? "Validação inconclusiva."
                        });
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[ERRO] Confira ImportHistory {historyId} antes de repetir ({ex.GetType().Name}).");
                    reports.Write(file, "FALHA_HISTORICO", timer.ElapsedMilliseconds, prepared, result,
                        $"Falha ao finalizar o histórico {historyId}. {failure}", readMs, prepareMs, validationMs, sessionState);
                    return 2;
                }
            }

            Console.WriteLine($"  [ImportHistory] {(approved ? "Completed" : "Failed")} | {historyId} | {timer.ElapsedMilliseconds} ms");
            Console.WriteLine($"  Inseridos: {inserted} | Reutilizados: {ignored} | Rejeitados: {rejected}");
            if (failure != null) Console.WriteLine($"  [{status}] {failure}");
            reports.Write(file, status, timer.ElapsedMilliseconds, prepared, result, failure,
                readMs, prepareMs, validationMs, sessionState, inserted, ignored, rejected, counts);
            if (cancelled) return 2;
            if (result == null)
            {
                notValidated++;
                continue;
            }

            if (approved) ok++;
            else withErrors++;
            errors += result.Errors;
            warnings += result.Warnings;
            information += result.Information;
            Console.WriteLine($"  [{status}] {prepared!.RetainedCount}/{prepared.OriginalCount} entradas | " +
                $"Erros: {result.Errors} | Avisos: {result.Warnings} | Informações: {result.Information}");
            Console.WriteLine($"  {sessionState} | Leitura: {readMs} ms | Preparo: {prepareMs} ms | Validação HTTP: {validationMs} ms");
        }

        Console.WriteLine($"Concluídos: {ok}/{files.Count} | Com erros: {withErrors} | " +
            $"Sem validação concluída: {notValidated} | Já importados: {skipped}");
        Console.WriteLine($"Validador FHIR | Erros: {errors} | Avisos: {warnings} | Informações: {information}");
        return notValidated > 0 ? 2 : withErrors > 0 ? 1 : 0;
    }

    private static string? ReadBundleId(string json)
    {
        // O Synthea pode omitir Bundle.id. Nunca substituí-lo pelo ID do paciente.
        try
        {
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;
            if (root.ValueKind == JsonValueKind.Object &&
                root.TryGetProperty("resourceType", out var type) &&
                type.ValueKind == JsonValueKind.String && type.GetString() == "Bundle" &&
                root.TryGetProperty("id", out var id) && id.ValueKind == JsonValueKind.String &&
                id.GetString() is { Length: > 0 and <= 64 } value)
                return value;
        }
        catch (JsonException)
        {
            // O preparo fará a validação e o erro será registrado com o hash original.
        }
        return null;
    }
}
