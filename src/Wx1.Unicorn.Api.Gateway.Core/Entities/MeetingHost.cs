using Wx1.Unicorn.Api.Shared.Entities.Base;

namespace Wx1.Unicorn.Api.Gateway.Core.Entities;

public class MeetingHost : BaseEntity
{
    // Crm Ids
    public Guid OrganisationId { get; set; }

    // PM Ids
    public Guid MeetingId { get; set; }
}
