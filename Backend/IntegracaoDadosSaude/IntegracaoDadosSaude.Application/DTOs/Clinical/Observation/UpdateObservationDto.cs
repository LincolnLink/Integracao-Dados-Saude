namespace IntegracaoDadosSaude.Application.DTOs.Clinical.Observation
{
    public class UpdateObservationDto
    {
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public bool IsActive { get; set; }
    }
}
