using Wx1.Unicorn.Api.Shared.Entities.Base;

namespace Wx1.Unicorn.Api.Crm.Core.Entities;

public class Organisation : BaseEntity
{
    public string Name { get; set; }
    public string Description { get; set; }

    // Navigation props
    public OrganisationType Type { get; set; }

    #nullable enable
        public Country? Country { get; set; }
    #nullable disable

    public ICollection<Department> Departments { get; set; }

    // Unshadowed ids
    public Guid TypeId { get; set; }
    public Guid? CountryId { get; set; }
}
