namespace IntegracaoDadosSaude.Domain.Entities.Clinical
{
    public class Observation
    {
        public Guid Id { get; set; }

        public Guid PatientId { get; set; }
        public Patient Patient { get; set; } = null!;

        public Guid? EncounterId { get; set; }
        public Encounter? Encounter { get; set; }

        public string Status { get; set; } = string.Empty;

        public string? CategorySystem { get; set; }
        public string? CategoryCode { get; set; }
        public string? CategoryDisplay { get; set; }

        public string? CodeSystem { get; set; }
        public string? CodeValue { get; set; }
        public string? CodeDisplay { get; set; }
        public string? CodeText { get; set; }

        // valueQuantity
        public decimal? QuantityValue { get; set; }
        public string? QuantityUnit { get; set; }
        public string? QuantitySystem { get; set; }
        public string? QuantityCode { get; set; }

        // valueCodeableConcept
        public string? ValueConceptSystem { get; set; }
        public string? ValueConceptCode { get; set; }
        public string? ValueConceptDisplay { get; set; }
        public string? ValueConceptText { get; set; }

        // valueString
        public string? ValueString { get; set; }

        public DateTimeOffset? EffectiveDateTime { get; set; }
        public DateTimeOffset? Issued { get; set; }

        public ICollection<ObservationComponent> Components { get; set; }
            = new List<ObservationComponent>();
    }
}
