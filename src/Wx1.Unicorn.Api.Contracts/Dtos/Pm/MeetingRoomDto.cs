using System;

namespace Wx1.Unicorn.Api.Contracts.Dtos.Pm;

public class MeetingRoomDto : IDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public int Capacity { get; set; }
    public string Description { get; set; }

    [SwaggerIgnore]
    public IEnumerable<MeetingDto> Meetings { get; set; }
}
