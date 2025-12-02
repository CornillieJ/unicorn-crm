using Wx1.Unicorn.Api.Shared.Entities.Base;

namespace Wx1.Unicorn.Api.Pm.Core.Entities;

public class Topic : BaseEntity
{
    public string Name { get; set; }
    public object Description { get; set; }

    // Navigation props
    public ICollection<Project> Projects { get; set; }
    public ICollection<Meeting> Meetings { get; set; }
    public ICollection<Session> Sessions { get; set; }
}
