using Wx1.Unicorn.Api.Shared.Entities.Base;

namespace Wx1.Unicorn.Api.Gateway.Core.Entities;

public class ClassificationClearance : BaseEntity
{
    // CRM Ids
    public Guid ClearanceId { get; set; }

    // PM Ids
    public Guid ClassificationId { get; set; }
}
