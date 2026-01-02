using Wx1.Unicorn.Api.Shared.Entities.Base;

namespace Wx1.Unicorn.Api.Gateway.Core.Entities;

public class MeetingAttendee : BaseEntity
{
    public int SeatNumber { get; set; }

    public ICollection<Logistic> Logistics { get; set; }
    public LogisticProgressStatus ProgressStatus { get; set; }
    
    // Unshadowed Ids
    public Guid MeetingId { get; set; }
    public Guid PositionId { get; set; }
    public Guid PersonId { get; set; }
    public Guid ProgressStatusId { get; set; }
}