namespace IntegracaoDadosSaude.Domain.Entities.Clinical
{
    /// <summary>
    /// Essa classe representa um episódio de reação alérgica, por exemplo: o paciente tomou um medicamento e apresentou urticária.
    /// </summary>
    public class AllergyIntoleranceReaction
    {
        public Guid Id { get; set; }

        public Guid AllergyIntoleranceId { get; set; }
        public AllergyIntolerance AllergyIntolerance { get; set; } = null!;

        public string? SubstanceSystem { get; set; }
        public string? SubstanceCode { get; set; }
        public string? SubstanceDisplay { get; set; }

        public string? Description { get; set; }

        public DateTime? Onset { get; set; }

        public string? Severity { get; set; }

        public string? ExposureRouteSystem { get; set; }
        public string? ExposureRouteCode { get; set; }
        public string? ExposureRouteDisplay { get; set; }

        public ICollection<AllergyIntoleranceReactionManifestation>
            Manifestations
        { get; set; }
            = new List<AllergyIntoleranceReactionManifestation>();
    }
}
