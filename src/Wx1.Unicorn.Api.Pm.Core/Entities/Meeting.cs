using Wx1.Unicorn.Api.Shared.Entities.Base;

namespace Wx1.Unicorn.Api.Pm.Core.Entities;

public class Meeting : BaseEntity
{
    public string Name { get; set; }
    public string Description { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string ExtraRequirements { get; set; }

    // Navigation props
    public MeetingType MeetingType { get; set; }
    public Event Event { get; set; }
    public MeetingRoom? MeetingRoom { get; set; }
    public SecurityLevel SecurityLevel { get; set; }
    public ClassificationLevel ClassificationLevel { get; set; }
    public ICollection<Session> Sessions { get; set; }
    public ICollection<Topic> Topics { get; set; }
    public ICollection<Document> Documents { get; set; }
    public RequestStatus RequestStatus { get; set; }
    public ProgressStatus ProgressStatus { get; set; }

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
