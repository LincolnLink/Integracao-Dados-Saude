namespace IntegracaoDadosSaude.Application.DTOs.Patient
{
    public class PatientDto
    {
        public Guid Id { get; set; }

        public string Cpf { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public DateOnly BirthDate { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
