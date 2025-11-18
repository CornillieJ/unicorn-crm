using System;
using System.Collections.Generic;

namespace Wx1.Unicorn.Api.Contracts.Dtos.Crm;

public class CountryDto: IDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Abbreviation { get; set; }

    // Navigation
    public ICollection<ServiceDto> Services { get; set; }
    public ICollection<OrganisationDto> Organisations { get; set; }
    public ICollection<PersonDto> People { get; set; }
}
