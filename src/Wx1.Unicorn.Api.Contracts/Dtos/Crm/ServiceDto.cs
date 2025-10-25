using System;
using System.Collections.Generic;

namespace Wx1.Unicorn.Api.Contracts.Dtos.Crm;

public class ServiceDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Address { get; set; }

    // Navigation
    public CountryDto Country { get; set; }
    public ICollection<AmenityDto> Amenities { get; set; }

    // Ids
    public Guid CountryId { get; set; }
}
