using System.ComponentModel.DataAnnotations;
using Wx1.Unicorn.Api.Shared.Entities.Base;

namespace Wx1.Unicorn.Api.Crm.Core.Entities;

public class Person : BaseEntity
{
    public string FirstName { get; set; }
    public string LastName { get; set; }

    [DataType(DataType.EmailAddress)]
    public string Email { get; set; }

    [DataType(DataType.PhoneNumber)]
    public string Phone { get; set; }

    [DataType(DataType.PhoneNumber)]
    public string Mobile { get; set; }
    public string Street { get; set; }
    public string Number { get; set; }

    [DataType(DataType.PostalCode)]
    public string PostalCode { get; set; }
    public string City { get; set; }

    [DataType(DataType.Html)]
    public string Website { get; set; }

    // Navigation props
    public Department? Department { get; set; }
    public Country Country { get; set; }
    public ClearanceLevel ClearanceLevel { get; set; }
    public ICollection<Relation> Relations =>
        RelationsAsPerson1?.Concat(RelationsAsPerson2 ?? [])?.ToList();
    public ICollection<Relation> RelationsAsPerson1 { get; set; }
    public ICollection<Relation> RelationsAsPerson2 { get; set; }
    public ICollection<Insight> Insights { get; set; }
    public ICollection<History> Histories { get; set; }
    public ICollection<Position> Positions { get; set; }
    public ICollection<Document> Documents { get; set; }
    public ICollection<LicensePlate> LicensePlates { get; set; }
    public ICollection<PointOfContact> PointsOfContact { get; set; }

    // Unshadowed Ids
    public Guid? DepartmentId { get; set; }
    public Guid? CountryId { get; set; }
    public Guid? ClearanceLevelId { get; set; }
}
