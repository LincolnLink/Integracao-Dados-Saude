namespace IntegracaoDadosSaude.Application.DTOs.Clinical.Procedure
{
    public class UpdateProcedureDto
    {
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public DateTime PerformedAt { get; set; }

        public bool IsActive { get; set; }
    }
}
