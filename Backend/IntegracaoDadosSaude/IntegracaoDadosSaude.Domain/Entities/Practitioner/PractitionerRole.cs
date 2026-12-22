namespace IntegracaoDadosSaude.Domain.Entities
{
    /// <summary>
    /// Vinculo do profissional com a organização.
    /// </summary>
    public class PractitionerRole
    {
        public Guid Id { get; set; }

        public Guid PractitionerId { get; set; }
        public Practitioner Practitioner { get; set; } = null!;

        public Guid OrganizationId { get; set; }
        public Organization Organization { get; set; } = null!;

        public bool Active { get; set; } = true;
    }
}
