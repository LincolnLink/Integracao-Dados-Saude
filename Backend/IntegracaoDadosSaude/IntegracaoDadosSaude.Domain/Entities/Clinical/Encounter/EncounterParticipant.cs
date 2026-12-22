namespace IntegracaoDadosSaude.Domain.Entities.Clinical
{
    /// <summary>
    /// Participantes da consulta
    /// </summary>
    public class EncounterParticipant
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid EncounterId { get; set; }
        public Encounter Encounter { get; set; } = null!;

        public Guid? PractitionerId { get; set; }
        public Practitioner? Practitioner { get; set; }

        public Guid? PractitionerRoleId { get; set; }
        public PractitionerRole? PractitionerRole { get; set; }

        public DateTimeOffset? PeriodStart { get; set; }
        public DateTimeOffset? PeriodEnd { get; set; }
    }
}
