using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;

namespace Wx1.Unicorn.Api.Pm.Core.Services.Models.RequestModels;

public class MeetingRoomCreateRequestModel : ICreateRequestModel
{
    public string Name { get; set; }
    public int AmountOfSeats { get; set; }
    public string Description { get; set; }
    public IEnumerable<Guid> MeetingIds { get; set; }
}
