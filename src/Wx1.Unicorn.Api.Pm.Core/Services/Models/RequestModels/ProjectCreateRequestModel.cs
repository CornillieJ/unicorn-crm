using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;

namespace Wx1.Unicorn.Api.Pm.Core.Services.Models.RequestModels;

public class ProjectCreateRequestModel : ICreateRequestModel
{
    public string Title { get; set; }
    public string Description { get; set; }
    public string GeographicZone { get; set; }
    
    // navigation ids
    public Guid ProjectTypeId { get; set; }
    public Guid ProjectStatusId { get; set; }
    public Guid RequestStatusId { get; set; }
    public Guid ProgressStatusId { get; set; }
    public Guid? ClassificationLevelId { get; set; }
    public IEnumerable<Guid> EventIds { get; set; }
    public IEnumerable<Guid> TopicIds { get; set; }
    public IEnumerable<Guid> DocumentIds { get; set; }
}
