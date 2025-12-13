using Wx1.Unicorn.Api.Shared.Entities.Base;

namespace Wx1.Unicorn.Api.Pm.Core.Entities;

public class Event : BaseEntity
{
    public string Name { get; set; }
    public string Description { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    // Navigation props
    public Project Project { get; set; }
    public ICollection<Meeting> Meetings { get; set; }

    // Unshadowed Ids
    public Guid ProjectId { get; set; }
}
