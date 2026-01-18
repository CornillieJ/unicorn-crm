namespace Wx1.Unicorn.Blazor.Models.Pm;

public class SessionModel : IModel
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public DateTime StartDateTime { get; set; }
    public DateTime EndDateTime { get; set; }

    public SessionTypeModel SessionType { get; set; }
    public ProgressStatusModel ProgressStatus { get; set; }
    public RequestStatusModel RequestStatus { get; set; }
    public MeetingModel Meeting { get; set; }
    public TopicModel Topic { get; set; }
}
