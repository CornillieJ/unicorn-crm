using System;
using System.Collections.Generic;

namespace Wx1.Unicorn.Api.Contracts.Dtos.Crm;

public class AmenityDto: IDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }

    // Navigation
    public ICollection<ServiceDto> Services { get; set; }
}
