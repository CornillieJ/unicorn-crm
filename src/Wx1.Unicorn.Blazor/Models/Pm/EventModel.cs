namespace Wx1.Unicorn.Blazor.Models.Pm;

public class EventModel : IModel
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    public ProjectModel Project { get; set; }
    public ICollection<MeetingModel> Meetings { get; set; }
}
