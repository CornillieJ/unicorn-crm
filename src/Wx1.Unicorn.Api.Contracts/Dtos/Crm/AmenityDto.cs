using System;
using System.Collections.Generic;
using Swashbuckle.AspNetCore.Annotations;

namespace Wx1.Unicorn.Api.Contracts.Dtos.Crm;

public class AmenityDto : IDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }

    // Navigation
    [SwaggerIgnore]
    public ICollection<ServiceDto> Services { get; set; }
}
