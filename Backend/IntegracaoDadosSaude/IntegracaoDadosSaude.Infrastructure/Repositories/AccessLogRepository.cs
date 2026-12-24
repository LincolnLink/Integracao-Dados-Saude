using IntegracaoDadosSaude.Domain.Entities;
using IntegracaoDadosSaude.Domain.Filters;
using IntegracaoDadosSaude.Domain.Interfaces.Repositories;
using IntegracaoDadosSaude.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace IntegracaoDadosSaude.Infrastructure.Repositories
{
    public class AccessLogRepository
        : GenericRepository<AccessLog>, IAccessLogRepository
    {
        public AccessLogRepository(AppDbContext context)
            : base(context)
        {
        }

        public async Task<IEnumerable<AccessLog>> GetByPatientIdAsync(
            Guid patientId)
        {
            return await _dbSet
                .AsNoTracking()
                .Where(a => a.PatientId == patientId)
                .OrderByDescending(a => a.OccurredAt)
                .ThenByDescending(a => a.Id)
                .ToListAsync();
        }

        public async Task<IEnumerable<AccessLog>> GetByPractitionerIdAsync(
            Guid practitionerId)
        {
            return await _dbSet
                .AsNoTracking()
                .Where(a => a.PractitionerId == practitionerId)
                .OrderByDescending(a => a.OccurredAt)
                .ThenByDescending(a => a.Id)
                .ToListAsync();
        }

        public async Task<IEnumerable<AccessLog>> GetByRequestIdAsync(
            string requestId)
        {
            return await _dbSet
                .AsNoTracking()
                .Where(a => a.RequestId == requestId)
                .OrderByDescending(a => a.OccurredAt)
                .ThenByDescending(a => a.Id)
                .ToListAsync();
        }

        public async Task<(List<AccessLog> Items, int TotalCount)>
            SearchAsync(AccessLogFilter filter)
        {
            ArgumentNullException.ThrowIfNull(filter);

            if (filter.Page < 1)
            {
                throw new ArgumentException(
                    "A página deve ser maior ou igual a 1.");
            }

            if (filter.PageSize < 1 || filter.PageSize > 100)
            {
                throw new ArgumentException(
                    "A quantidade de registros deve estar entre 1 e 100.");
            }

            if (filter.StartDate.HasValue &&
                filter.EndDate.HasValue &&
                filter.StartDate.Value >= filter.EndDate.Value)
            {
                throw new ArgumentException(
                    "A data inicial deve ser anterior à data final.");
            }

            var query = _dbSet
                .AsNoTracking()
                .AsQueryable();

            if (filter.ActorUserId.HasValue)
            {
                query = query.Where(a =>
                    a.ActorUserId == filter.ActorUserId.Value);
            }

            if (filter.PatientId.HasValue)
            {
                query = query.Where(a =>
                    a.PatientId == filter.PatientId.Value);
            }

            if (filter.PractitionerId.HasValue)
            {
                query = query.Where(a =>
                    a.PractitionerId == filter.PractitionerId.Value);
            }

            if (filter.OrganizationId.HasValue)
            {
                query = query.Where(a =>
                    a.OrganizationId == filter.OrganizationId.Value);
            }

            if (filter.ResourceId.HasValue)
            {
                query = query.Where(a =>
                    a.ResourceId == filter.ResourceId.Value);
            }

            if (!string.IsNullOrWhiteSpace(filter.ActorRole))
            {
                query = query.Where(a =>
                    a.ActorRole == filter.ActorRole);
            }

            if (!string.IsNullOrWhiteSpace(filter.Action))
            {
                query = query.Where(a =>
                    a.Action == filter.Action);
            }

            if (!string.IsNullOrWhiteSpace(filter.ResourceType))
            {
                query = query.Where(a =>
                    a.ResourceType == filter.ResourceType);
            }

            if (!string.IsNullOrWhiteSpace(filter.Outcome))
            {
                query = query.Where(a =>
                    a.Outcome == filter.Outcome);
            }

            if (!string.IsNullOrWhiteSpace(filter.RequestId))
            {
                query = query.Where(a =>
                    a.RequestId == filter.RequestId);
            }

            if (filter.StartDate.HasValue)
            {
                query = query.Where(a =>
                    a.OccurredAt >= filter.StartDate.Value);
            }

            if (filter.EndDate.HasValue)
            {
                query = query.Where(a =>
                    a.OccurredAt < filter.EndDate.Value);
            }

            var totalCount = await query.CountAsync();

            var offset = (long)(filter.Page - 1) * filter.PageSize;

            if (offset >= totalCount)
            {
                return (new List<AccessLog>(), totalCount);
            }

            var items = await query
                .OrderByDescending(a => a.OccurredAt)
                .ThenByDescending(a => a.Id)
                .Skip((int)offset)
                .Take(filter.PageSize)
                .ToListAsync();

            return (items, totalCount);
        }
    }
}