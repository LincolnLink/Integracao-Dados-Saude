
namespace IntegracaoDadosSaude.Domain.Entities.Clinical
{
    /// <summary>
    /// Laudos e documentos
    /// </summary>
    public class DocumentReference
    {
        public Guid Id { get; set; }

        public Guid? PatientId { get; set; }
        public Patient? Patient { get; set; }

        public string Status { get; set; } = string.Empty;

        public string? Description { get; set; }

        public DateTime? Date { get; set; }

        public ICollection<DocumentReferenceContent> Content
        { get; set; } = new List<DocumentReferenceContent>();
    }

    public class DocumentReferenceContent
    {
        public Guid Id { get; set; }

        public Guid DocumentReferenceId { get; set; }
        public DocumentReference DocumentReference { get; set; } = null!;

        public string? ContentType { get; set; }

        public string? Url { get; set; }

        public string? Title { get; set; }
    }
}
