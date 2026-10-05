namespace IntegracaoDadosSaude.Application.DTOs.Patient
{
    public class UpdatePatientDto
    {
        public string Name { get; set; } = string.Empty;

        public DateOnly BirthDate { get; set; }

        public bool IsActive { get; set; }
    }
}
