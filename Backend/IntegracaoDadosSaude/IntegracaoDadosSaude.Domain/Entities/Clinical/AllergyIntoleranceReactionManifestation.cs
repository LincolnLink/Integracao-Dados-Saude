namespace IntegracaoDadosSaude.Domain.Entities.Clinical
{
    /// <summary>
    /// Essa tabela auxiliar armazenará os sintomas apresentados durante uma reação.
    /// </summary>
    public class AllergyIntoleranceReactionManifestation
    {
        public Guid Id { get; set; }

        public Guid AllergyIntoleranceReactionId { get; set; }
        public AllergyIntoleranceReaction AllergyIntoleranceReaction
        { get; set; } = null!;

        public string? System { get; set; }

        public string? Code { get; set; }

        public string? Display { get; set; }

        public string? Text { get; set; }
    }
}
