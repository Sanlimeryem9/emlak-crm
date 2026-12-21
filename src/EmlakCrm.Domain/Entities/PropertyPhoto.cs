namespace EmlakCrm.Domain.Entities;

// A photo of a property. The file lives on disk; only its name is stored here.
public class PropertyPhoto : BaseEntity
{
    public int PropertyId { get; set; }
    public Property Property { get; set; } = null!;

    public required string FileName { get; set; }      // e.g. "3f2a….jpg" inside the property's folder
    public required string ContentType { get; set; }
    public long SizeBytes { get; set; }
    public int SortOrder { get; set; }
    public bool IsCover { get; set; }
}
