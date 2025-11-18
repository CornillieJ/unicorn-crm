using Wx1.Unicorn.Api.Shared.Entities.Base;

namespace Wx1.Unicorn.Api.Crm.Core.Entities;

public class Document : BaseEntity
{
    public string Name { get; set; }
    public string DocumentUrl { get; set; }
    public string ContentType { get; set; }
    public string Description { get; set; }

    // Navigation props
    public Person Person { get; set; }
    public DocumentType Type { get; set; }

    // Unshadowed Ids
    public Guid PersonId { get; set; }
    public Guid TypeId { get; set; }
}
