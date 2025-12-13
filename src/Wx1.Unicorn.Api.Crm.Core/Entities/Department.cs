using System.ComponentModel.DataAnnotations;
using Wx1.Unicorn.Api.Shared.Entities.Base;

namespace Wx1.Unicorn.Api.Crm.Core.Entities;

public class Department : BaseEntity
{
    public string Name { get; set; }
    public string Description { get; set; }
    public string Street { get; set; }
    public string Number { get; set; }

    [DataType(DataType.PostalCode)]
    public string PostalCode { get; set; }
    public string City { get; set; }

    // Navigation props
    public Organisation Organisation { get; set; }
    public ICollection<PointOfContact> PointsOfContact { get; set; }
    public ICollection<Person> People { get; set; }
    public ICollection<LicensePlate> LicensePlates { get; set; }

    // Unshadowed Ids
    public Guid OrganisationId { get; set; }
}
