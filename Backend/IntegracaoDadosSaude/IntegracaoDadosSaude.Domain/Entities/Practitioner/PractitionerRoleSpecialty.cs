namespace IntegracaoDadosSaude.Domain.Entities
{
    /// <summary>
    /// Essa classe representa as especialidades associadas à atuação de um profissional em uma organização.
    /// </summary>
    public class PractitionerRoleSpecialty
    {
        public Guid Id { get; set; }

        public Guid PractitionerRoleId { get; set; }
        public PractitionerRole PractitionerRole { get; set; } = null!;

        public string? System { get; set; }

        public string? Code { get; set; }

        public string? Display { get; set; }

        public string? Text { get; set; }
    }
}
