namespace IntegracaoDadosSaude.Domain.Filters
{
    public class AuditEventFilter
    {
        public string? RequestId { get; set; }

        public string? TypeCode { get; set; }

        public string? Action { get; set; }

        public string? Outcome { get; set; }

        public string? WhoReference { get; set; }

        public string? WhatReference { get; set; }

        public string? AgentAltId { get; set; }

        public DateTimeOffset? StartDate { get; set; }

        public DateTimeOffset? EndDate { get; set; }

        public int Page { get; set; } = 1;

        public int PageSize { get; set; } = 20;
    }
}