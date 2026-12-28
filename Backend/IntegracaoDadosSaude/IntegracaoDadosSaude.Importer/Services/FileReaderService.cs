using IntegracaoDadosSaude.Importer.Configuration;
using Microsoft.Extensions.Options;

namespace IntegracaoDadosSaude.Importer.Services
{
    public class FileReaderService
    {
        private readonly ImportSettings _settings;

        public FileReaderService(
            IOptions<ImportSettings> settings)
        {
            _settings = settings.Value;
        }

        public string GetInputDirectory()
        {
            return Path.GetFullPath(
                _settings.InputDirectory,
                Directory.GetCurrentDirectory());
        }

        public IEnumerable<string> GetJsonFiles()
        {
            var directory = GetInputDirectory();

            if (!Directory.Exists(directory))
            {
                throw new DirectoryNotFoundException(
                    $"Pasta de entrada não encontrada: {directory}");
            }

            return Directory
                .EnumerateFiles(
                    directory,
                    "*.json",
                    SearchOption.TopDirectoryOnly)
                .OrderBy(
                    file => file,
                    StringComparer.OrdinalIgnoreCase);
        }

        public async Task<string> ReadFileAsync(
            string filePath,
            CancellationToken cancellationToken = default)
        {
            return await File.ReadAllTextAsync(
                filePath,
                cancellationToken);
        }
    }
}