using System;

namespace Wx1.Unicorn.Api.Contracts.Dtos.Pm;

public class MeetingRoomDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public int Capacity { get; set; }
}
