using Wx1.Unicorn.Api.Shared.Entities.Base;

namespace Wx1.Unicorn.Api.Pm.Core.Entities;

public class SessionType : BaseEntity
{
    public string Name { get; set; }
    public string Description { get; set; }

    // Navigation props
    public ICollection<Session> Sessions { get; set; }
}
