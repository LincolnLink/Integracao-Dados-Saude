using IntegracaoDadosSaude.Application.DTOs.ImportHistory;
using IntegracaoDadosSaude.Application.Interfaces;
using IntegracaoDadosSaude.Domain.Entities;
using IntegracaoDadosSaude.Domain.Enums;
using IntegracaoDadosSaude.Domain.Interfaces;
using IntegracaoDadosSaude.Domain.Interfaces.Repositories;

namespace IntegracaoDadosSaude.Application.Services
{
    public class ImportHistoryService : IImportHistoryService
    {
        private readonly IImportHistoryRepository _importHistoryRepository;
        private readonly IUnitOfWork _unitOfWork;

        public ImportHistoryService(
            IImportHistoryRepository importHistoryRepository,
            IUnitOfWork unitOfWork)
        {
            _importHistoryRepository = importHistoryRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Guid> StartAsync(
            StartImportHistoryDto dto)
        {
            ValidateStart(dto);

            var history = new ImportHistory
            {
                Id = Guid.NewGuid(),
                ExecutionId = dto.ExecutionId,
                FileName = dto.FileName,
                SourceBundleId = dto.SourceBundleId,
                FileHash = dto.FileHash?.ToLowerInvariant(),
                Status = ImportStatus.Processing,
                InsertedCount = 0,
                IgnoredCount = 0,
                RejectedCount = 0,
                DurationMs = null,
                ErrorMessage = null,
                CreatedAt = DateTime.UtcNow
            };

            await _importHistoryRepository.AddAsync(history);

            await _unitOfWork.SaveChangesAsync();

            return history.Id;
        }

        public async Task FinishAsync(
            Guid id,
            FinishImportHistoryDto dto)
        {
            var history = await _importHistoryRepository
                .GetByIdForUpdateAsync(id);

            if (history is null)
            {
                throw new KeyNotFoundException(
                    "Histórico de importação não encontrado.");
            }

            if (history.Status != ImportStatus.Processing)
            {
                throw new InvalidOperationException(
                    "A importação já foi finalizada.");
            }

            ValidateFinish(dto);

            history.Status = dto.Status;
            history.InsertedCount = dto.InsertedCount;
            history.IgnoredCount = dto.IgnoredCount;
            history.RejectedCount = dto.RejectedCount;
            history.DurationMs = dto.DurationMs;
            history.ErrorMessage = NormalizeMessage(dto.ErrorMessage);

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<Guid> RegisterSkippedAsync(
            StartImportHistoryDto dto,
            long durationMs)
        {
            ValidateStart(dto);

            if (durationMs < 0)
            {
                throw new ArgumentException(
                    "A duração não pode ser negativa.");
            }

            if (string.IsNullOrWhiteSpace(dto.FileHash))
            {
                throw new ArgumentException(
                    "O hash é obrigatório para verificar duplicidade.");
            }

            var alreadyImported = await HasCompletedImportAsync(
                dto.FileHash);

            if (!alreadyImported)
            {
                throw new InvalidOperationException(
                    "Não existe uma importação concluída para este arquivo.");
            }

            var history = new ImportHistory
            {
                Id = Guid.NewGuid(),
                ExecutionId = dto.ExecutionId,
                FileName = dto.FileName,
                SourceBundleId = dto.SourceBundleId,
                FileHash = dto.FileHash.ToLowerInvariant(),
                Status = ImportStatus.Skipped,
                InsertedCount = 0,
                IgnoredCount = 0,
                RejectedCount = 0,
                DurationMs = durationMs,
                ErrorMessage = "Arquivo já importado com sucesso anteriormente.",
                CreatedAt = DateTime.UtcNow
            };

            await _importHistoryRepository.AddAsync(history);

            await _unitOfWork.SaveChangesAsync();

            return history.Id;
        }

        public async Task<bool> HasCompletedImportAsync(
            string fileHash)
        {
            ValidateHash(fileHash);

            return await _importHistoryRepository
                .HasCompletedImportAsync(fileHash.ToLowerInvariant());
        }

        public async Task<ImportHistoryDto?> GetByIdAsync(Guid id)
        {
            var history = await _importHistoryRepository
                .GetByIdAsync(id);

            return history is null
                ? null
                : MapToDto(history);
        }

        public async Task<IEnumerable<ImportHistoryDto>>
            GetByExecutionIdAsync(Guid executionId)
        {
            if (executionId == Guid.Empty)
            {
                throw new ArgumentException(
                    "O identificador da execução é obrigatório.");
            }

            var histories = await _importHistoryRepository
                .GetByExecutionIdAsync(executionId);

            return histories.Select(MapToDto).ToList();
        }

        public async Task<IEnumerable<ImportHistoryDto>>
            GetByPeriodAsync(DateTime startDate, DateTime endDate)
        {
            if (startDate >= endDate)
            {
                throw new ArgumentException(
                    "A data inicial deve ser anterior à data final.");
            }

            if (startDate.Kind != DateTimeKind.Utc ||
                endDate.Kind != DateTimeKind.Utc)
            {
                throw new ArgumentException(
                    "As datas devem estar em UTC.");
            }

            var histories = await _importHistoryRepository
                .GetByPeriodAsync(startDate, endDate);

            return histories.Select(MapToDto).ToList();
        }

        private static void ValidateStart(
            StartImportHistoryDto dto)
        {
            if (dto.ExecutionId == Guid.Empty)
            {
                throw new ArgumentException(
                    "O identificador da execução é obrigatório.");
            }

            if (string.IsNullOrWhiteSpace(dto.FileName))
            {
                throw new ArgumentException(
                    "O nome do arquivo é obrigatório.");
            }

            if (dto.FileName.Length > 260)
            {
                throw new ArgumentException(
                    "O nome do arquivo deve possuir até 260 caracteres.");
            }

            if (dto.SourceBundleId?.Length > 64)
            {
                throw new ArgumentException(
                    "O identificador do Bundle deve possuir até 64 caracteres.");
            }

            if (dto.FileHash is not null)
            {
                ValidateHash(dto.FileHash);
            }
        }

        private static void ValidateHash(string fileHash)
        {
            if (string.IsNullOrWhiteSpace(fileHash) ||
                fileHash.Length != 64 ||
                !fileHash.All(Uri.IsHexDigit))
            {
                throw new ArgumentException(
                    "O hash SHA-256 deve possuir 64 caracteres hexadecimais.");
            }
        }

        private static void ValidateFinish(
            FinishImportHistoryDto dto)
        {
            if (dto.Status is not
                (ImportStatus.Completed or
                 ImportStatus.Partial or
                 ImportStatus.Validated or
                 ImportStatus.Failed))
            {
                throw new ArgumentException(
                    "Status de finalização inválido.");
            }

            if (dto.Status == ImportStatus.Validated &&
                (dto.InsertedCount != 0 || dto.IgnoredCount != 0 ||
                 dto.RejectedCount != 0 || !string.IsNullOrWhiteSpace(dto.ErrorMessage)))
            {
                throw new ArgumentException(
                    "Uma validação aprovada deve ter contadores de importação zerados e nenhuma falha.");
            }

            if (dto.InsertedCount < 0 ||
                dto.IgnoredCount < 0 ||
                dto.RejectedCount < 0)
            {
                throw new ArgumentException(
                    "As quantidades não podem ser negativas.");
            }

            if (dto.DurationMs < 0)
            {
                throw new ArgumentException(
                    "A duração não pode ser negativa.");
            }

            if (dto.Status == ImportStatus.Completed &&
                dto.RejectedCount > 0)
            {
                throw new ArgumentException(
                    "Uma importação concluída não pode possuir rejeições.");
            }

            if (dto.Status == ImportStatus.Partial &&
                dto.RejectedCount == 0)
            {
                throw new ArgumentException(
                    "Uma importação parcial deve possuir rejeições.");
            }

            if ((dto.Status == ImportStatus.Failed ||
                 dto.Status == ImportStatus.Partial) &&
                string.IsNullOrWhiteSpace(dto.ErrorMessage))
            {
                throw new ArgumentException(
                    "Informe o motivo da falha ou da importação parcial.");
            }
        }

        private static string? NormalizeMessage(string? message)
        {
            if (string.IsNullOrWhiteSpace(message))
                return null;

            return message.Length > 2000
                ? message[..2000]
                : message;
        }

        private static ImportHistoryDto MapToDto(
            ImportHistory history)
        {
            return new ImportHistoryDto
            {
                Id = history.Id,
                ExecutionId = history.ExecutionId,
                FileName = history.FileName,
                SourceBundleId = history.SourceBundleId,
                FileHash = history.FileHash,
                Status = history.Status,
                InsertedCount = history.InsertedCount,
                IgnoredCount = history.IgnoredCount,
                RejectedCount = history.RejectedCount,
                DurationMs = history.DurationMs,
                ErrorMessage = history.ErrorMessage,

                CreatedAt = DateTime.SpecifyKind(
                    history.CreatedAt,
                    DateTimeKind.Utc)
            };
        }
    }
}
