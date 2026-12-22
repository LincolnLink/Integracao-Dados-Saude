
namespace IntegracaoDadosSaude.Domain.Entities
{
    /// <summary>
    /// Familiar ou responsável
    /// </summary>
    public class RelatedPerson
    {
        public Guid Id { get; set; }

        public Guid PatientId { get; set; }
        public Patient Patient { get; set; } = null!;

        public string Name { get; set; } = string.Empty;

        public bool Active { get; set; } = true;
    }
}
