using Wx1.Unicorn.Api.Shared.Entities.Base;

namespace Wx1.Unicorn.Api.Gateway.Core.Entities;

public class Encounter : BaseEntity
{
    //CRM Ids
    public Guid RelationId { get; set; }

    //PM Ids
    public Guid MeetingId { get; set; }
}
