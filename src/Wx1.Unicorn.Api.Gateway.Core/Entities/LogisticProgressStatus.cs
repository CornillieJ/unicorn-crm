using Wx1.Unicorn.Api.Shared.Entities.Base;

namespace Wx1.Unicorn.Api.Gateway.Core.Entities;

public class LogisticProgressStatus : BaseEntity
{
    // LogisticsProgressStatus : To Plan, Planned, Preparing, Ready, Ongoing, Done, Waiting for next, Cancelled, ...
    public string Name { get; set; }
    public string Description { get; set; }
    
    // Navigation props
    public ICollection<Logistic> Logistics { get; set; }
}