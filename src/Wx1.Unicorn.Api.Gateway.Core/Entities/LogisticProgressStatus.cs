using Wx1.Unicorn.Api.Shared.Entities.Base;

namespace Wx1.Unicorn.Api.Gateway.Core.Entities;

public class LogisticProgressStatus : BaseEntity
{
    public string Name { get; set; }
    public string Description { get; set; }
    
    // Navigation props
    public ICollection<Logistic> Logistics { get; set; }
}