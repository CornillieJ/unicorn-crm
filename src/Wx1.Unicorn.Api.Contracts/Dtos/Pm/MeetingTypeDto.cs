using System;

namespace Wx1.Unicorn.Api.Contracts.Dtos.Pm;

public class MeetingTypeDto : IDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
}
