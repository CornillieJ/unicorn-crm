using Wx1.Unicorn.Api.Shared.Entities.Base;

namespace Wx1.Unicorn.Api.Pm.Core.Entities;

public class Document : BaseEntity
{
    public string Name { get; set; }
    public string DocumentUrl { get; set; }
    public string ContentType { get; set; }
    public string Description { get; set; }

    // Navigation props
    public DocumentType Type { get; set; }
    public ICollection<Project> Projects { get; set; }
    public ICollection<Meeting> Meetings { get; set; }

    // Unshadowed Ids
    public Guid TypeId { get; set; }
}
