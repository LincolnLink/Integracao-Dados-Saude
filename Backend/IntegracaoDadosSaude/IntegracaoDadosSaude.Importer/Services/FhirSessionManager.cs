using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using IntegracaoDadosSaude.Application.DTOs.FhirValidation;
using IntegracaoDadosSaude.Application.Interfaces;
using Microsoft.Extensions.Configuration;

namespace IntegracaoDadosSaude.Importer.Services;

// Um escopo por execução do console. O motor de validação fica no servidor Java.
// O único dado salvo aqui é o identificador da sessão do wrapper local.
public sealed class FhirSessionManager : IDisposable
{
    private readonly IFhirValidationService _validator;
    private readonly SemaphoreSlim _gate = new(1, 1);
    private FileStream? _cache;
    private string? _sessionId;
    public string LastState { get; private set; } = "Pendente";

    public FhirSessionManager(IFhirValidationService validator, IConfiguration configuration)
    {
        _validator = validator;
        var section = configuration.GetRequiredSection("FhirValidator");
        string context = string.Join("|", section["BaseUrl"], section["ValidateEndpoint"] ?? "validate",
            section["FhirVersion"], "txServer=null", "importer-v1");
        string key = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(context)))[..24];
        try
        {
            string local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            if (string.IsNullOrWhiteSpace(local)) throw new IOException("Perfil local indisponível.");
            string folder = Path.Combine(local, "IntegracaoDadosSaude", "Importer");
            Directory.CreateDirectory(folder);

            // O arquivo fica reservado até o fim do lote. Outro console usará sessão própria.
            _cache = new FileStream(Path.Combine(folder, $"fhir-{key}.session"),
                FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
            if (_cache.Length == 36)
            {
                byte[] bytes = new byte[36];
                _cache.ReadExactly(bytes);
                _sessionId = CanonicalId(Encoding.ASCII.GetString(bytes));
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            DisableDiskCache();
        }
        Console.WriteLine(_sessionId == null
            ? "[Sessão] Sem ID disponível. A primeira validação pode demorar."
            : "[Sessão] ID local encontrado. O Java verificará se a sessão está ativa.");
    }

    public async Task<FhirValidationResultDto> ValidateAsync(
        string fileName, string json, CancellationToken token)
    {
        await _gate.WaitAsync(token);
        try
        {
            string? previous = _sessionId;
            LastState = "Inconclusiva";
            // Mesmo com o ID em cache, cada JSON passa pelo POST de validação.
            var result = await _validator.ValidateAsync(fileName, json, previous, token);
            string? next = CanonicalId(result.SessionId);
            LastState = next == null ? "Sem ID" : previous == null ? "Inicial" :
                next == previous ? "Mesmo ID" : "Novo ID";
            if (previous != next)
            {
                _sessionId = next;
                SaveId();
            }
            return result;
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<int> WarmUpAsync(CancellationToken token)
    {
        const string sample = """
            {"resourceType":"Practitioner","active":true,"name":[{"family":"Teste","given":["Exemplo"]}]}
            """;
        Console.WriteLine("Aquecimento com médico fictício. Sem leitura da entrada ou acesso ao banco.");
        for (int attempt = 1; attempt <= 2; attempt++)
        {
            long start = Stopwatch.GetTimestamp();
            var result = await ValidateAsync("aquecimento.json", sample, token);
            double ms = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
            Console.WriteLine($"Teste {attempt} | {LastState} | {ms:F2} ms | Erros: {result.Errors} | Avisos: {result.Warnings}");
            if (result.HasErrors) return 1;
        }

        if (_cache == null || _sessionId == null || LastState != "Mesmo ID")
        {
            Console.WriteLine("[AVISO] Não foi possível confirmar a continuidade da sessão entre execuções.");
            return 2;
        }

        Console.WriteLine("[OK] O segundo teste retornou o mesmo ID. Identificador salvo no perfil local.");
        return 0;
    }

    private static string? CanonicalId(string? id) =>
        Guid.TryParseExact(id, "D", out Guid value) && value != Guid.Empty ? value.ToString("D") : null;

    private void SaveId()
    {
        if (_cache == null) return;
        try
        {
            _cache.SetLength(0);
            _cache.Position = 0;
            if (_sessionId != null) _cache.Write(Encoding.ASCII.GetBytes(_sessionId));
            _cache.Flush(true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            DisableDiskCache();
        }
    }

    private void DisableDiskCache()
    {
        _cache?.Dispose();
        _cache = null;
        Console.WriteLine("[AVISO] Cache local ocupado ou indisponível. Sessão apenas em memória neste lote.");
    }

    public void Dispose()
    {
        _cache?.Dispose();
        _gate.Dispose();
    }
}
