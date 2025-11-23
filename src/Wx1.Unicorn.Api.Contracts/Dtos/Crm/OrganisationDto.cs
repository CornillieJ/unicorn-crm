using System;
using System.Collections.Generic;
using Swashbuckle.AspNetCore.Annotations;

namespace Wx1.Unicorn.Api.Contracts.Dtos.Crm;

public class OrganisationDto : IDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }

    // Navigation
    [SwaggerIgnore]
    public OrganisationTypeDto Type { get; set; }

    [SwaggerIgnore]
    public CountryDto Country { get; set; }

    [SwaggerIgnore]
    public ICollection<DepartmentDto> Departments { get; set; }

    // Unshadowed ids
    public Guid TypeId { get; set; }
    public Guid? CountryId { get; set; }
}
