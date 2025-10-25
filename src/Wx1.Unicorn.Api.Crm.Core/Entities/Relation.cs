using Wx1.Unicorn.Api.Shared.Entities.Base;
namespace Wx1.Unicorn.Api.Crm.Core.Entities;

public class Relation : BaseEntity
{
    // Navigation props
    public Person Person1 { get; set; }
    public Person Person2 { get; set; }
    
    // Unshadowed Ids
    public Guid Person1Id { get; set; }
    public Guid Person2Id { get; set; }
    
}
