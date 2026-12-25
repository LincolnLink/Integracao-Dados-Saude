using IntegracaoDadosSaude.Domain.Entities.Auditing;
using IntegracaoDadosSaude.Domain.Filters;
using IntegracaoDadosSaude.Domain.Interfaces.Repositories.Auditing;
using IntegracaoDadosSaude.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace IntegracaoDadosSaude.Infrastructure.Repositories.Auditing
{
    public class AuditEventRepository
        : GenericRepository<AuditEvent>, IAuditEventRepository
    {
        public AuditEventRepository(AppDbContext context)
            : base(context)
        {
        }

        public async Task<AuditEvent?> GetByIdWithDetailsAsync(Guid id)
        {
            return await _dbSet
                .AsNoTracking()
                .Include(a => a.Agents)
                .Include(a => a.Entities)
                .AsSplitQuery()
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<List<AuditEvent>> GetByRequestIdAsync(
            string requestId)
        {
            return await _dbSet
                .AsNoTracking()
                .Include(a => a.Agents)
                .Include(a => a.Entities)
                .AsSplitQuery()
                .Where(a => a.RequestId == requestId)
                .OrderByDescending(a => a.Recorded)
                .ThenByDescending(a => a.Id)
                .ToListAsync();
        }

        public async Task<(List<AuditEvent> Items, int TotalCount)>
            SearchAsync(AuditEventFilter filter)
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

            if (!string.IsNullOrWhiteSpace(filter.RequestId))
            {
                query = query.Where(a =>
                    a.RequestId == filter.RequestId);
            }

            if (!string.IsNullOrWhiteSpace(filter.TypeCode))
            {
                query = query.Where(a =>
                    a.TypeCode == filter.TypeCode);
            }

            if (!string.IsNullOrWhiteSpace(filter.Action))
            {
                query = query.Where(a =>
                    a.Action == filter.Action);
            }

            if (!string.IsNullOrWhiteSpace(filter.Outcome))
            {
                query = query.Where(a =>
                    a.Outcome == filter.Outcome);
            }

            if (!string.IsNullOrWhiteSpace(filter.WhoReference) ||
                !string.IsNullOrWhiteSpace(filter.AgentAltId))
            {
                var whoReference = string.IsNullOrWhiteSpace(
                    filter.WhoReference)
                    ? null
                    : filter.WhoReference;

                var agentAltId = string.IsNullOrWhiteSpace(
                    filter.AgentAltId)
                    ? null
                    : filter.AgentAltId;

                query = query.Where(a =>
                    a.Agents.Any(agent =>
                        (whoReference == null ||
                         agent.WhoReference == whoReference) &&
                        (agentAltId == null ||
                         agent.AltId == agentAltId)));
            }

            if (!string.IsNullOrWhiteSpace(filter.WhatReference))
            {
                query = query.Where(a =>
                    a.Entities.Any(entity =>
                        entity.WhatReference == filter.WhatReference));
            }

            if (filter.StartDate.HasValue)
            {
                query = query.Where(a =>
                    a.Recorded >= filter.StartDate.Value);
            }

            if (filter.EndDate.HasValue)
            {
                query = query.Where(a =>
                    a.Recorded < filter.EndDate.Value);
            }

            var totalCount = await query.CountAsync();

            var offset = (long)(filter.Page - 1) * filter.PageSize;

            if (offset >= totalCount)
            {
                return (new List<AuditEvent>(), totalCount);
            }

            var items = await query
                .Include(a => a.Agents)
                .Include(a => a.Entities)
                .AsSplitQuery()
                .OrderByDescending(a => a.Recorded)
                .ThenByDescending(a => a.Id)
                .Skip((int)offset)
                .Take(filter.PageSize)
                .ToListAsync();

            return (items, totalCount);
        }
    }
}