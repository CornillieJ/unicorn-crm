using System;
using System.Collections.Generic;

namespace Wx1.Unicorn.Api.Contracts.Dtos.Pm;

public class MeetingDto: IDto
{
    public Guid Id { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string ExtraRequirements { get; set; }

    public MeetingTypeDto MeetingType { get; set; }
    public EventDto Event { get; set; }
    public MeetingRoomDto MeetingRoom { get; set; }
    public SecurityLevelDto SecurityLevel { get; set; }
    public ClassificationLevelDto ClassificationLevel { get; set; }
    public ICollection<SessionDto> Sessions { get; set; }
    public ICollection<TopicDto> Topics { get; set; }
    public ICollection<DocumentDto> Documents { get; set; }
    public RequestStatusDto RequestStatus { get; set; }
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
