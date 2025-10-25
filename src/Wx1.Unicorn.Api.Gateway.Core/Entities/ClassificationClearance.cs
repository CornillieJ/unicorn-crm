using Wx1.Unicorn.Api.Shared.Entities.Base;

namespace Wx1.Unicorn.Api.Gateway.Core.Entities;

public class ClassificationClearance : BaseEntity
{
    // Unshadowed Ids
    public Guid ClassificationId { get; set; }
    public Guid ClearanceId { get; set; }
}
