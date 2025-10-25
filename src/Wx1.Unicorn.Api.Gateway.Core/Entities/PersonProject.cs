using Wx1.Unicorn.Api.Shared.Entities.Base;

namespace Wx1.Unicorn.Api.Gateway.Core.Entities;

public class PersonProject : BaseEntity
{
    // Unshadowed Ids
    public Guid PersonId { get; set; }
    public Guid ProjectId { get; set; }
}
