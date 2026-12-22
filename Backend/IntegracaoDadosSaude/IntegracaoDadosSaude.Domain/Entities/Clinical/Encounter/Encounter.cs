namespace IntegracaoDadosSaude.Domain.Entities.Clinical
{
    /// <summary>
    /// Registro da consulta
    /// </summary>
    public class Encounter
    {
        public Guid Id { get; set; }

        public Guid PatientId { get; set; }
        public Patient Patient { get; set; } = null!;

        public Guid? OrganizationId { get; set; }
        public Organization? Organization { get; set; }

        public string Status { get; set; } = string.Empty;

        public string ClassSystem { get; set; } = string.Empty;
        public string ClassCode { get; set; } = string.Empty;
        public string? ClassDisplay { get; set; }

        public DateTimeOffset? PeriodStart { get; set; }
        public DateTimeOffset? PeriodEnd { get; set; }

        public ICollection<EncounterParticipant> Participants { get; set; } = new List<EncounterParticipant>();

        public ICollection<EncounterType> Type { get; set; } = new List<EncounterType>();

        public ICollection<EncounterReasonCode> ReasonCode { get; set; } = new List<EncounterReasonCode>();

        public EncounterHospitalization? Hospitalization { get; set; }
    }
}
