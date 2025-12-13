using Wx1.Unicorn.Api.Shared.Entities.Base;

namespace Wx1.Unicorn.Api.Gateway.Core.Entities;

public class MeetingLocation : BaseEntity
{
    // Unshadowed Ids
    public Guid MeetingId { get; set; }
    public Guid LocationId { get; set; }
}
