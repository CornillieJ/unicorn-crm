using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Swashbuckle.AspNetCore.Annotations;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;

namespace Wx1.Unicorn.Api.Contracts.Dtos.Gateway;

public class PersonGwDto : IDto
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
    [SwaggerIgnore]
    public DepartmentDto Department { get; set; }

    [SwaggerIgnore]
    public CountryDto Country { get; set; }

    [SwaggerIgnore]
    public ClassificationGwDto Classification { get; set; }

    [SwaggerIgnore]
    public IEnumerable<RelationDto> Relations { get; set; }

    [SwaggerIgnore]
    public IEnumerable<InsightDto> Insights { get; set; }

    [SwaggerIgnore]
    public IEnumerable<HistoryDto> Histories { get; set; }

    [SwaggerIgnore]
    public IEnumerable<PositionDto> Positions { get; set; }

    [SwaggerIgnore]
    public IEnumerable<DocumentDto> Documents { get; set; }

    [SwaggerIgnore]
    public IEnumerable<LicensePlateDto> LicensePlates { get; set; }

    [SwaggerIgnore]
    public IEnumerable<PointOfContactDto> PointsOfContact { get; set; }

    // Gateway-specific properties
    [SwaggerIgnore]
    public IEnumerable<AttendeeGwDto> Attendances { get; set; }

    // Ids
    public Guid DepartmentId { get; set; }
    public Guid CountryId { get; set; }
    public Guid SecurityLevelId { get; set; }
    public IEnumerable<Guid> PositionIds { get; set; }
    public IEnumerable<Guid> LicensePlateIds { get; set; }
    public IEnumerable<Guid> AttendanceIds { get; set; }
}
