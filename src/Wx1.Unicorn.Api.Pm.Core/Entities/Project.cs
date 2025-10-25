using Wx1.Unicorn.Api.Shared.Entities.Base;

namespace Wx1.Unicorn.Api.Pm.Core.Entities;

public class Project : BaseEntity
{
    public string Title { get; set; }
    public string Description { get; set; }
    public string GeographicZone { get; set; }

    // Navigation props
    public ProjectType ProjectType { get; set; }
    public ProjectStatus ProjectStatus { get; set; }
    public RequestStatus RequestStatus { get; set; }
    public ProgressStatus ProgressStatus { get; set; }
    public ClassificationLevel? ClassificationLevel { get; set; }
    public ICollection<Event> Events { get; set; }
    public ICollection<Topic> Topics { get; set; }
    public ICollection<Document> Documents { get; set; }

    // Unshadowed Ids
    public Guid ProjectTypeId { get; set; }
    public Guid ProjectStatusId { get; set; }
    public Guid? ClassificationLevelId { get; set; }
    public Guid RequestStatusId { get; set; }
    public Guid ProgressStatusId { get; set; }
}
