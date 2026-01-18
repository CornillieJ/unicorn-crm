using Wx1.Unicorn.Api.Shared.Entities.Base;

namespace Wx1.Unicorn.Api.Gateway.Core.Entities
{
    public class LocationMeeting : BaseEntity
    {
        public Guid LocationId { get; set; }
        public Guid MeetingId { get; set; }
        public Location Location { get; set; }
    }
}
