using System;
using System.Collections.Generic;
using Swashbuckle.AspNetCore.Annotations;

namespace Wx1.Unicorn.Api.Contracts.Dtos.Crm;

public class ClearanceLevelDto : IDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }

    // Navigation
    [SwaggerIgnore]
    public ICollection<PersonDto> People { get; set; }
}
