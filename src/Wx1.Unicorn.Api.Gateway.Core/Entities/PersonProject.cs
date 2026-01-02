using Wx1.Unicorn.Api.Shared.Entities.Base;

namespace Wx1.Unicorn.Api.Gateway.Core.Entities;

public class PersonProject : BaseEntity
{
    // Crm Ids
    public Guid PersonId { get; set; }

    // PM Ids
    public Guid ProjectId { get; set; }
}
