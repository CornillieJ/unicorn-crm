using System;

namespace Wx1.Unicorn.Api.Contracts.Dtos.Pm;

public class RequestStatusDto : IDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }

    [SwaggerIgnore]
    public ICollection<SessionDto> Sessions { get; set; }
}
