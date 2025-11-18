using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Wx1.Unicorn.Api.Contracts.Dtos.Crm;

public class PersonDto: IDto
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
    public DepartmentDto Department { get; set; }
    public CountryDto Country { get; set; }
    public ClearanceLevelDto ClearanceLevel { get; set; }
    public ICollection<RelationDto> Relations { get; set; }
    public ICollection<InsightDto> Insights { get; set; }
    public ICollection<HistoryDto> Histories { get; set; }
    public ICollection<PositionDto> Positions { get; set; }
    public ICollection<DocumentDto> Documents { get; set; }
    public ICollection<LicensePlateDto> LicensePlates { get; set; }
    public ICollection<PointOfContactDto> PointsOfContact { get; set; }

    // Ids
    public Guid DepartmentId { get; set; }
    public Guid CountryId { get; set; }
    public Guid ClearanceLevelId { get; set; }
}
