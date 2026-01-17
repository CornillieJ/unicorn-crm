namespace Wx1.Unicorn.Blazor.Models.Pm;

public class ProjectModel : IModel
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string GeographicZone { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public ProjectTypeModel ProjectType { get; set; }
    public RequestStatusModel RequestStatus { get; set; }
    public ProgressStatusModel ProgressStatus { get; set; }
    public ClassificationLevelModel ClassificationLevel { get; set; }
    public ICollection<EventModel> Events { get; set; }
    public ICollection<TopicModel> Topics { get; set; }
    public ICollection<DocumentModel> Documents { get; set; }
}
