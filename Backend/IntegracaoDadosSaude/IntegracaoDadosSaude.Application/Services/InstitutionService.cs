using FluentValidation;
using IntegracaoDadosSaude.Application.DTOs.Institution;
using IntegracaoDadosSaude.Application.Interfaces;
using IntegracaoDadosSaude.Domain.Entities;
using IntegracaoDadosSaude.Domain.Interfaces;
using IntegracaoDadosSaude.Domain.Interfaces.Repositories;

namespace IntegracaoDadosSaude.Application.Services
{
    public class InstitutionService : IInstitutionService
    {
        private readonly IInstitutionRepository _institutionRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IValidator<CreateInstitutionDto> _createValidator;
        private readonly IValidator<UpdateInstitutionDto> _updateValidator;

        public InstitutionService(
            IInstitutionRepository institutionRepository,
            IUnitOfWork unitOfWork,
            IValidator<CreateInstitutionDto> createValidator,
            IValidator<UpdateInstitutionDto> updateValidator)
        {
            _institutionRepository = institutionRepository;
            _unitOfWork = unitOfWork;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
        }

        public async Task<IEnumerable<InstitutionDto>> GetAllAsync()
        {
            var institutions = await _institutionRepository.GetAllAsync();

            return institutions.Select(ToDto);
        }

        public async Task<InstitutionDto?> GetByIdAsync(Guid id)
        {
            var institution = await _institutionRepository.GetByIdAsync(id);

            return institution is null ? null : ToDto(institution);
        }

        public async Task<InstitutionDto> CreateAsync(CreateInstitutionDto dto)
        {
            await _createValidator.ValidateAndThrowAsync(dto);

            var existing = await _institutionRepository.GetByCnpjAsync(dto.Cnpj);

            if (existing is not null)
                throw new InvalidOperationException(
                    "Já existe uma instituição cadastrada com esse CNPJ.");

            var institution = new Institution
            {
                Id = Guid.NewGuid(),
                Name = dto.Name.Trim(),
                Cnpj = dto.Cnpj,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            await _institutionRepository.AddAsync(institution);
            await _unitOfWork.SaveChangesAsync();

            return ToDto(institution);
        }

        public async Task<bool> UpdateAsync(Guid id, UpdateInstitutionDto dto)
        {
            await _updateValidator.ValidateAndThrowAsync(dto);

            var institution = await _institutionRepository.GetByIdAsync(id);

            if (institution is null)
                return false;

            var existing = await _institutionRepository.GetByCnpjAsync(dto.Cnpj);

            if (existing is not null && existing.Id != id)
                throw new InvalidOperationException(
                    "Já existe outra instituição cadastrada com esse CNPJ.");

            institution.Name = dto.Name.Trim();
            institution.Cnpj = dto.Cnpj;
            institution.IsActive = dto.IsActive;

            _institutionRepository.Update(institution);

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        private static InstitutionDto ToDto(Institution institution)
        {
            return new InstitutionDto
            {
                Id = institution.Id,
                Name = institution.Name,
                Cnpj = institution.Cnpj,
                IsActive = institution.IsActive,
                CreatedAt = institution.CreatedAt
            };
        }
    }
}
