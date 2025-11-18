using System;
using Swashbuckle.AspNetCore.Annotations;

namespace Wx1.Unicorn.Api.Contracts.Dtos.Crm;

public class RelationDto : IDto
{
    public Guid Id { get; set; }

    [SwaggerIgnore]
    public PersonDto Person1 { get; set; }

    [SwaggerIgnore]
    public PersonDto Person2 { get; set; }

    public Guid Person1Id { get; set; }
    public Guid Person2Id { get; set; }
}
