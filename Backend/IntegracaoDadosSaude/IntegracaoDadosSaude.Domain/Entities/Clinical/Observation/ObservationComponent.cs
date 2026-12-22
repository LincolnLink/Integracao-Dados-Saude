namespace IntegracaoDadosSaude.Domain.Entities.Clinical
{
    public class ObservationComponent
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid ObservationId { get; set; }
        public Observation Observation { get; set; } = null!;

        public string? CodeSystem { get; set; }
        public string? CodeValue { get; set; }
        public string? CodeDisplay { get; set; }
        public string? CodeText { get; set; }

        public decimal? QuantityValue { get; set; }
        public string? QuantityUnit { get; set; }
        public string? QuantitySystem { get; set; }
        public string? QuantityCode { get; set; }
    }
}
