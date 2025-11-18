using System;
using System.Collections.Generic;

namespace Wx1.Unicorn.Api.Contracts.Dtos.Crm;

public class OrganisationDto: IDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }

    public OrganisationTypeDto Type { get; set; }
    public CountryDto Country { get; set; }
    public ICollection<DepartmentDto> Departments { get; set; }

    public Guid TypeId { get; set; }
    public Guid? CountryId { get; set; }
}
