using System;
using System.Collections.Generic;
using Swashbuckle.AspNetCore.Annotations;

namespace Wx1.Unicorn.Api.Contracts.Dtos.Crm;

public class DepartmentDto : IDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string Street { get; set; }
    public string Number { get; set; }
    public string PostalCode { get; set; }
    public string City { get; set; }

    public Guid OrganisationId { get; set; }

    // Navigation
    [SwaggerIgnore]
    public OrganisationDto Organisation { get; set; }

    [SwaggerIgnore]
    public ICollection<PointOfContactDto> PointsOfContact { get; set; }

    [SwaggerIgnore]
    public ICollection<PersonDto> People { get; set; }

    [SwaggerIgnore]
    public ICollection<LicensePlateDto> LicensePlates { get; set; }
}
