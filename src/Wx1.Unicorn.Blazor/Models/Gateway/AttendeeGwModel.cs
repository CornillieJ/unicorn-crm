using Wx1.Unicorn.Blazor.Models.Pm;

namespace Wx1.Unicorn.Blazor.Models.Gateway;

public class AttendeeGwModel : IModel
{
    public Guid Id { get; set; }

    public int SeatNumber { get; set; }
    public Guid MeetingId { get; set; }
    public Guid PositionId { get; set; }
    public Guid PersonId { get; set; }

    // Navigation
    public IEnumerable<LogisticGwModel> Logistics { get; set; }

    public IEnumerable<Guid> LogisticsIds { get; set; }
}
