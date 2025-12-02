using System;

namespace Wx1.Unicorn.Api.Contracts.Dtos.Pm;

public class TopicDto : IDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    
    public ICollection<ProjectDto> Projects { get; set; }
    public ICollection<MeetingDto> Meetings { get; set; }
    public IEnumerable<SessionDto> Sessions { get; set; }
}
