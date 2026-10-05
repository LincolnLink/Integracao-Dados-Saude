namespace IntegracaoDadosSaude.Application.DTOs.Patient
{
    public class CreatePatientDto
    {
        public string Cpf { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public DateOnly BirthDate { get; set; }
    }
}
