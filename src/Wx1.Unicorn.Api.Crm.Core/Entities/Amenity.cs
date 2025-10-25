using Wx1.Unicorn.Api.Shared.Entities.Base;

namespace Wx1.Unicorn.Api.Crm.Core.Entities;

public class Amenity : BaseEntity
{
    public string Name { get; set; }

    // Navigation props
    public ICollection<Service> Services { get; set; }
}
