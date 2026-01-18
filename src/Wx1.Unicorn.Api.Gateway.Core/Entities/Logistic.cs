using Wx1.Unicorn.Api.Shared.Entities.Base;

namespace Wx1.Unicorn.Api.Gateway.Core.Entities;

public class Logistic : BaseEntity
{
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal Price { get; set; }
    public string Description { get; set; }
    public string ExtraInfo { get; set; }

    // Navigation props
    public ICollection<MeetingAttendee> Attendees { get; set; }
    public Location StartLocation { get; set; }
    public Location EndLocation { get; set; }
    public LogisticType Type { get; set; }
    public LogisticProgressStatus ProgressStatus { get; set; }

    // Unshadowed Ids
    public Guid TypeId { get; set; }
    public Guid ServiceId { get; set; }
    public Guid SecurityLevelId { get; set; }
    public Guid StartLocationId { get; set; }
    public Guid EndLocationId { get; set; }
    public Guid ProgressStatusId { get; set; }
}
