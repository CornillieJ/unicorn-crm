namespace Wx1.Unicorn.Blazor.Models.Pm;

public class TopicModel : IModel
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }

    public ICollection<ProjectModel> Projects { get; set; }
    public ICollection<MeetingModel> Meetings { get; set; }
    public IEnumerable<SessionModel> Sessions { get; set; }
}
