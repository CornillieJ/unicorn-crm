using Wx1.Unicorn.Api.Shared.Entities.Base;

namespace Wx1.Unicorn.Api.Crm.Core.Entities;

public class Country : BaseEntity
{
    public string Name { get; set; }
    public string Abbreviation { get; set; }

    // Navigation props
    public ICollection<Service> Services { get; set; }
    public ICollection<Organisation> Organisations { get; set; }
    public ICollection<Person> People { get; set; }
}
