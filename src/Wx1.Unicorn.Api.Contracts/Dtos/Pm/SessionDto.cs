using System;

namespace Wx1.Unicorn.Api.Contracts.Dtos.Pm;

public class SessionDto : IDto
{
    public Guid Id { get; set; }
    public string Title { get; set; }

    [SwaggerIgnore]
    public SessionTypeDto SessionType { get; set; }
    public Guid SessionTypeId { get; set; }
}
