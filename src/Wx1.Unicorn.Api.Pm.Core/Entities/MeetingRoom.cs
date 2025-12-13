using Wx1.Unicorn.Api.Shared.Entities.Base;

namespace Wx1.Unicorn.Api.Pm.Core.Entities;

public class MeetingRoom : BaseEntity
{
    public string Name { get; set; }
    public string Description { get; set; }
    public int AmountOfSeats { get; set; }

    // Navigation props
    public ICollection<Meeting> Meetings { get; set; }
}
