using System;
using System.Collections.Generic;
using Swashbuckle.AspNetCore.Annotations;

namespace Wx1.Unicorn.Api.Contracts.Dtos.Crm;

public class CountryDto : IDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Abbreviation { get; set; }

    // Navigation
    [SwaggerIgnore]
    public ICollection<ServiceDto> Services { get; set; }

    [SwaggerIgnore]
    public ICollection<OrganisationDto> Organisations { get; set; }

    [SwaggerIgnore]
    public ICollection<PersonDto> People { get; set; }
}
