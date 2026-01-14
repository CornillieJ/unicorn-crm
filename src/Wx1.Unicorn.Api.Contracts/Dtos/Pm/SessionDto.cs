using System;

namespace Wx1.Unicorn.Api.Contracts.Dtos.Pm;

public class SessionDto : IDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public DateTime StartDateTime { get; set; }
    public DateTime EndDateTime { get; set; }
    
    [SwaggerIgnore]
    public SessionTypeDto SessionType { get; set; }

    [SwaggerIgnore]
    public ProgressStatusDto ProgressStatus { get; set; }

    [SwaggerIgnore]
    public RequestStatusDto RequestStatus { get; set; }

    [SwaggerIgnore]
    public MeetingDto Meeting { get; set; }

    [SwaggerIgnore]
    public TopicDto Topic { get; set; }
}
