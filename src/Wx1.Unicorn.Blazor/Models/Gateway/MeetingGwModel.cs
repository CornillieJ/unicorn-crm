using Wx1.Unicorn.Blazor.Models.Pm;

namespace Wx1.Unicorn.Blazor.Models.Gateway;

public class MeetingGwModel : IModel
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string ExtraRequirements { get; set; }

    public MeetingTypeModel MeetingType { get; set; }
    public EventModel Event { get; set; }
    public MeetingRoomModel MeetingRoom { get; set; }
    public ClassificationGwModel Classification { get; set; }
    public ICollection<SessionModel> Sessions { get; set; }
    public ICollection<TopicModel> Topics { get; set; }
    public ICollection<DocumentModel> Documents { get; set; }
    public RequestStatusModel RequestStatus { get; set; }
    public ProgressStatusModel ProgressStatus { get; set; }

    // Gateway-specific properties
    public IEnumerable<AttendeeGwModel> Attendees { get; set; }
    public MeetingHostGwModel HostGw { get; set; }
    public LocationGwModel LocationGw { get; set; }
    public EncounterGwModel EncounterGw { get; set; }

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
