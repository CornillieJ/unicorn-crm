namespace Wx1.Unicorn.Blazor.Models.Pm;

public class MeetingModel : IModel
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string ExtraRequirements { get; set; }

    public MeetingTypeModel MeetingType { get; set; }
    public EventModel Event { get; set; }
    public MeetingRoomModel MeetingRoom { get; set; }
    public SecurityLevelModel SecurityLevel { get; set; }
    public ClassificationLevelModel ClassificationLevel { get; set; }
    public ICollection<SessionModel> Sessions { get; set; }
    public ICollection<TopicModel> Topics { get; set; }
    public ICollection<DocumentModel> Documents { get; set; }
    public RequestStatusModel RequestStatus { get; set; }
    public ProgressStatusModel ProgressStatus { get; set; }
}
