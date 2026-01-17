using Wx1.Unicorn.Blazor.Models.Pm;

namespace Wx1.Unicorn.Blazor.Models.Gateway;

public class ProjectGwModel : IModel
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string GeographicZone { get; set; }

    public ProjectTypeModel ProjectType { get; set; }
    public RequestStatusModel RequestStatus { get; set; }
    public ProgressStatusModel ProgressStatus { get; set; }
    public ClassificationGwModel Classification { get; set; }
    public ICollection<EventModel> Events { get; set; }
    public ICollection<TopicModel> Topics { get; set; }
    public ICollection<DocumentModel> Documents { get; set; }

    // Gateway-specific properties
    public IEnumerable<PersonProjectGwModel> PeopleInProject { get; set; }

    // Ids
    public Guid ProjectTypeId { get; set; }
    public Guid RequestStatusId { get; set; }
    public Guid ProgressStatusId { get; set; }
    public Guid SecurityLevelId { get; set; }
    public IEnumerable<Guid> PeopleInProjectIds { get; set; }
}
