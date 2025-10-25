using Wx1.Unicorn.Api.Shared.Entities.Base;

namespace Wx1.Unicorn.Api.Crm.Core.Entities;

public class Position : BaseEntity
{
    public string Title { get; set; }

    // Navigation props
    public ICollection<Person> People { get; set; }
}
