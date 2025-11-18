using System;
using System.Collections.Generic;

namespace Wx1.Unicorn.Api.Contracts.Dtos.Pm;

public class EventDto : IDto
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public DateTime Date { get; set; }

    [SwaggerIgnore]
    public ICollection<MeetingDto> Meetings { get; set; }
}
