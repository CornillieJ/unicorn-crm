using Wx1.Unicorn.Api.Shared.Entities.Base;

namespace Wx1.Unicorn.Api.Gateway.Core.Entities;

public class LogisticType : BaseEntity
{
    public string Name { get; set; }
    
    // Navigation props
    public ICollection<Logistic> Logistics { get; set; }
    
}
