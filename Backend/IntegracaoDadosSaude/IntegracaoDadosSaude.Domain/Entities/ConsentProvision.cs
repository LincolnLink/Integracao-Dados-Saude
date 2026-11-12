namespace IntegracaoDadosSaude.Domain.Entities
{
    /// <summary>
    /// configuração do consedimento do paciente.
    /// </summary>
    public class ConsentProvision
    {
        public Guid Id { get; set; }

        public Guid ConsentId { get; set; }
        public Consent Consent { get; set; } = null!;

        public Guid? ParentProvisionId { get; set; }
        public ConsentProvision? ParentProvision { get; set; }

        public string? Type { get; set; }

        public DateTime? PeriodStart { get; set; }
        public DateTime? PeriodEnd { get; set; }

        public ICollection<ConsentProvisionActor> Actors { get; set; }
            = new List<ConsentProvisionActor>();

        public ICollection<ConsentProvision> Children { get; set; }
            = new List<ConsentProvision>();
    }
}
