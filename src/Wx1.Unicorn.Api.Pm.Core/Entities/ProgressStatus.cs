using Wx1.Unicorn.Api.Shared.Entities.Base;
namespace Wx1.Unicorn.Api.Pm.Core.Entities;

public class ProgressStatus : BaseEntity
{
    // ProgressStatus : ToPlan, Planned, Preparing, Ready, Ongoing, Done, Cancelled, ...
    public string Name { get; set; }
    public string Description { get; set; }
    
    // Navigation props
    public ICollection<Project> Projects { get; set; }
    public ICollection<Meeting> Meetings { get; set; }
    public ICollection<Session> Sessions { get; set; }
    public ICollection<Event> Events { get; set; }
}