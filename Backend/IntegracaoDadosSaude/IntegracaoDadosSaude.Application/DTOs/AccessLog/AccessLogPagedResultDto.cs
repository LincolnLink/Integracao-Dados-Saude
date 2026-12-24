namespace IntegracaoDadosSaude.Application.DTOs.AccessLog
{
    public class AccessLogPagedResultDto
    {
        public int Page { get; set; }

        public int PageSize { get; set; }

        public int TotalCount { get; set; }

        public int TotalPages => PageSize > 0
            ? (int)Math.Ceiling((double)TotalCount / PageSize)
            : 0;

        public bool HasPreviousPage => Page > 1;

        public bool HasNextPage => Page < TotalPages;

        public List<AccessLogDto> Items { get; set; }
            = new List<AccessLogDto>();
    }
}