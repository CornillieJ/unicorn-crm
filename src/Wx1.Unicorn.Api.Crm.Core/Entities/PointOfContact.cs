using System.ComponentModel.DataAnnotations;
using Wx1.Unicorn.Api.Shared.Entities.Base;

namespace Wx1.Unicorn.Api.Crm.Core.Entities;

public class PointOfContact : BaseEntity
{
    public string Name { get; set; }

    [DataType(DataType.EmailAddress)]
    public string EmailAddress { get; set; }

    [DataType(DataType.PhoneNumber)]
    public string Phone { get; set; }

    [DataType(DataType.PhoneNumber)]
    public string Mobile { get; set; }

    // Navigation props
    public Department Department { get; set; }
    public Person? Person { get; set; }

    // Unshadowed ids
    public Guid DepartmentId { get; set; }
    public Guid? PersonId { get; set; }
}
