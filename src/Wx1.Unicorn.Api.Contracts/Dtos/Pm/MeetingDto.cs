using System;
using System.Collections.Generic;

namespace Wx1.Unicorn.Api.Contracts.Dtos.Pm;

public class MeetingDto : IDto
{
    public Guid Id { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string ExtraRequirements { get; set; }

    [SwaggerIgnore]
    public MeetingTypeDto MeetingType { get; set; }

    [SwaggerIgnore]
    public EventDto Event { get; set; }

    [SwaggerIgnore]
    public MeetingRoomDto MeetingRoom { get; set; }

    [SwaggerIgnore]
    public SecurityLevelDto SecurityLevel { get; set; }

    [SwaggerIgnore]
    public ClassificationLevelDto ClassificationLevel { get; set; }

    [SwaggerIgnore]
    public ICollection<SessionDto> Sessions { get; set; }

    [SwaggerIgnore]
    public ICollection<TopicDto> Topics { get; set; }

    [SwaggerIgnore]
    public ICollection<DocumentDto> Documents { get; set; }

    [SwaggerIgnore]
    public RequestStatusDto RequestStatus { get; set; }

    [SwaggerIgnore]
    public ProgressStatusDto ProgressStatus { get; set; }

    // Unshadowed Ids
    public Guid MeetingTypeId { get; set; }
    public Guid HostId { get; set; }
    public Guid EventId { get; set; }
    public Guid? RoomId { get; set; }
    public Guid SecurityLevelId { get; set; }
    public Guid ClassificationLevelId { get; set; }
    public Guid RequestStatusId { get; set; }
    public Guid ProgressStatusId { get; set; }
}
