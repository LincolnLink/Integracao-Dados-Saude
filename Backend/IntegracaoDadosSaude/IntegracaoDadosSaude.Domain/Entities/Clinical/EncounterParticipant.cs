namespace IntegracaoDadosSaude.Domain.Entities.Clinical
{
    /// <summary>
    /// Participantes da consulta
    /// </summary>
    public class EncounterParticipant
    {
        public Guid Id { get; set; }

        public Guid EncounterId { get; set; }
        public Encounter Encounter { get; set; } = null!;

        public Guid PractitionerRoleId { get; set; }
        public PractitionerRole PractitionerRole { get; set; } = null!;

        public DateTime? PeriodStart { get; set; }
        public DateTime? PeriodEnd { get; set; }
    }
}
