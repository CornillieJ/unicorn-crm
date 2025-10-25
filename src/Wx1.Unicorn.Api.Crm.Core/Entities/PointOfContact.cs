using Wx1.Unicorn.Api.Shared.Entities.Base;
namespace Wx1.Unicorn.Api.Crm.Core.Entities;

public class PointOfContact : BaseEntity
{
    public string Name { get; set; }
    public string EmailAddress { get; set; }
    public string Phone { get; set; }
    public string Mobile { get; set; }

    // Navigation props
    public Department Department { get; set; }
    public Person Person { get; set; }
    
    // Unshadowed ids
    public Guid DepartmentId { get; set; }
    public Guid PersonId { get; set; }
}
