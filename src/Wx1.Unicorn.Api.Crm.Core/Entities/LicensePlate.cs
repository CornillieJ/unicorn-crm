using Wx1.Unicorn.Api.Shared.Entities.Base;

namespace Wx1.Unicorn.Api.Crm.Core.Entities;

public class LicensePlate : BaseEntity
{
    public string Plate { get; set; }

    // Navigation props
    public ICollection<Department> Departments { get; set; }
    public ICollection<Person> People { get; set; }
}
