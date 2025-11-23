using System;
using Swashbuckle.AspNetCore.Annotations;

namespace Wx1.Unicorn.Api.Contracts.Dtos.Crm;

public class InsightDto : IDto
{
    public Guid Id { get; set; }
    public string Content { get; set; }

    // Navigation
    [SwaggerIgnore]
    public PersonDto Person { get; set; }

    [SwaggerIgnore]
    public InsightTypeDto Type { get; set; }

    // Ids
    public Guid PersonId { get; set; }
    public Guid TypeId { get; set; }
}
