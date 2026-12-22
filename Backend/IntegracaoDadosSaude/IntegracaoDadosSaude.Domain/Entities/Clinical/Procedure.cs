namespace IntegracaoDadosSaude.Domain.Entities.Clinical
{
    public class Procedure
    {
        public Guid Id { get; set; }

        public Guid PatientId { get; set; }
        public Patient Patient { get; set; } = null!;

        public Guid? EncounterId { get; set; }
        public Encounter? Encounter { get; set; }

        public string Status { get; set; } = string.Empty;

        public string? CodeSystem { get; set; }
        public string? CodeValue { get; set; }
        public string? CodeDisplay { get; set; }
        public string? CodeText { get; set; }

        public DateTimeOffset? PerformedStart { get; set; }
        public DateTimeOffset? PerformedEnd { get; set; }

        public ICollection<Condition> ReasonConditions { get; set; }
            = new List<Condition>();
    }
}
