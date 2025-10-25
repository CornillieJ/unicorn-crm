using Wx1.Unicorn.Api.Shared.Entities.Base;
namespace Wx1.Unicorn.Api.Crm.Core.Entities;

public class Insight : BaseEntity
{
    public string Content { get; set; }

    // Navigation props
    public Person Person { get; set; }
    public InsightType Type { get; set; }
    
    // Unshadowed Ids
    public Guid PersonId { get; set; }
    public Guid TypeId { get; set; }
}
