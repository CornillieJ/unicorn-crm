namespace Wx1.Unicorn.Blazor.Models.Pm;

public class MeetingRoomModel : IModel
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public int Capacity { get; set; }
    public string Description { get; set; }

    public IEnumerable<MeetingModel> Meetings { get; set; }
}
