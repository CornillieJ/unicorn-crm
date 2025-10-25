using Wx1.Unicorn.Api.Shared.Entities.Base;

namespace Wx1.Unicorn.Api.Gateway.Core.Entities;

public class Encounter : BaseEntity
{
    // Unshadowed Ids
    public Guid MeetingId { get; set; }
    public Guid RelationId { get; set; }
}
