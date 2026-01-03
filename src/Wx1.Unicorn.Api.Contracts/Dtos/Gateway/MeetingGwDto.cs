using System.Collections.Generic;
using Swashbuckle.AspNetCore.Annotations;
using Wx1.Unicorn.Api.Contracts.Dtos.Pm;

namespace Wx1.Unicorn.Api.Contracts.Dtos.Gateway;

public class MeetingGwDto : IDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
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
    public ClassificationGwDto Classification { get; set; }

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

    // Gateway-specific properties
    [SwaggerIgnore]
    public IEnumerable<AttendeeGwDto> Attendees { get; set; }

    [SwaggerIgnore]
    public MeetingHostGwDto HostGw { get; set; }

    [SwaggerIgnore]
    public LocationGwDto LocationGw { get; set; }

    [SwaggerIgnore]
    public EncounterGwDto EncounterGw { get; set; }

    // Ids
    public Guid MeetingTypeId { get; set; }
    public Guid EventId { get; set; }
    public Guid MeetingRoomId { get; set; }
    public Guid SecurityLevelId { get; set; }
    public Guid RequestStatusId { get; set; }
    public Guid ProgressStatusId { get; set; }
    public Guid HostId { get; set; }
    public Guid LocationId { get; set; }
    public Guid EncounterId { get; set; }
    public IEnumerable<Guid> AttendeeIds { get; set; }
}
