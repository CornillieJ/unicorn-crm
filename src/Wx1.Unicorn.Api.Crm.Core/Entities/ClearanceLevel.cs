using Wx1.Unicorn.Api.Shared.Entities.Base;

namespace Wx1.Unicorn.Api.Crm.Core.Entities;

public class ClearanceLevel : BaseEntity
{
    public string Name { get; set; }

    // Navigation props
    public ICollection<Person> People { get; set; }
}
