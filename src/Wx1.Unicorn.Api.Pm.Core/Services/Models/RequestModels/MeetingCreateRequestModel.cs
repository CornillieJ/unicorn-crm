using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;

namespace Wx1.Unicorn.Api.Pm.Core.Services.Models.RequestModels;

public class MeetingCreateRequestModel : ICreateRequestModel
{
    public string Title { get; set; }
    public string Description { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public string ExtraRequirements { get; set; }
    
    // navigation ids
    public Guid? MeetingRoomId { get; set; }
    public Guid MeetingTypeId { get; set; }
    public Guid EventId { get; set; }
    public Guid SecurityLevelId { get; set; }
    public Guid ClassificationLevelId { get; set; }
    public Guid RequestStatusId { get; set; }
    public Guid ProgressStatusId { get; set; }
    public IEnumerable<Guid> TopicIds { get; set; }
    public IEnumerable<Guid> SessionIds { get; set; }
    public IEnumerable<Guid> DocumentIds { get; set; }
}