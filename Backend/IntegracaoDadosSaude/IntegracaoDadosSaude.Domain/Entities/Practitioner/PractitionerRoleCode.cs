namespace IntegracaoDadosSaude.Domain.Entities
{
    /// <summary>
    /// codigo da profissão
    /// </summary>
    public class PractitionerRoleCode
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
