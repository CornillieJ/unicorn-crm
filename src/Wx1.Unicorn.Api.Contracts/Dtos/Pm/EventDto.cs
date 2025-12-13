using System;
using System.Collections.Generic;

namespace Wx1.Unicorn.Api.Contracts.Dtos.Pm;

public class EventDto : IDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    [SwaggerIgnore]
    public ProjectDto Project { get; set; }

    [SwaggerIgnore]
    public ICollection<MeetingDto> Meetings { get; set; }
}
