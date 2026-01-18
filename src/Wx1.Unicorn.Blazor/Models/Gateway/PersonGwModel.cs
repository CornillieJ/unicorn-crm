using System.ComponentModel.DataAnnotations;
using Wx1.Unicorn.Blazor.Models.Crm;

namespace Wx1.Unicorn.Blazor.Models.Gateway;

public class PersonGwModel : IModel
{
    public Guid Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public string Mobile { get; set; }
    public string Street { get; set; }
    public string Number { get; set; }

    [DataType(DataType.PostalCode)]
    public string PostalCode { get; set; }
    public string City { get; set; }
    public string Website { get; set; }

    // Navigation
    public DepartmentModel Department { get; set; }
    public CountryModel Country { get; set; }
    public ClassificationGwModel Classification { get; set; }
    public IEnumerable<RelationModel> Relations { get; set; }
    public IEnumerable<InsightModel> Insights { get; set; }
    public IEnumerable<HistoryModel> Histories { get; set; }
    public IEnumerable<PositionModel> Positions { get; set; }
    public IEnumerable<DocumentModel> Documents { get; set; }
    public IEnumerable<LicensePlateModel> LicensePlates { get; set; }
    public IEnumerable<PointOfContactModel> PointsOfContact { get; set; }

    // Gateway-specific properties
    public IEnumerable<AttendeeGwModel> Attendances { get; set; }

    // Ids
    public Guid DepartmentId { get; set; }
    public Guid CountryId { get; set; }
    public Guid SecurityLevelId { get; set; }
    public IEnumerable<Guid> PositionIds { get; set; }
    public IEnumerable<Guid> LicensePlateIds { get; set; }
    public IEnumerable<Guid> AttendanceIds { get; set; }
}
