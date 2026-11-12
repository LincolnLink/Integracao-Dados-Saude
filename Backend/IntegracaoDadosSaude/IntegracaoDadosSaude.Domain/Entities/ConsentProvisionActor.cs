namespace IntegracaoDadosSaude.Domain.Entities
{
    /// <summary>
    /// identificando a quem determinada regra de consentimento se aplica.
    /// </summary>
    public class ConsentProvisionActor
    {
        public Guid Id { get; set; }

        public Guid ConsentProvisionId { get; set; }
        public ConsentProvision ConsentProvision { get; set; } = null!;

        public string RoleSystem { get; set; } = string.Empty;
        public string RoleCode { get; set; } = string.Empty;
        public string? RoleDisplay { get; set; }

        public string Reference { get; set; } = string.Empty;
    }
}
