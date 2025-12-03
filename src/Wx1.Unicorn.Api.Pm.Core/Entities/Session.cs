using Wx1.Unicorn.Api.Shared.Entities.Base;

namespace Wx1.Unicorn.Api.Pm.Core.Entities;

public class Session : BaseEntity
{
    public string Name { get; set; }
    public string Description { get; set; }
    public DateTime StartDateTime { get; set; }
    public DateTime EndDateTime { get; set; }

    // Navigation props
    public SessionType SessionType { get; set; }
    public Meeting Meeting { get; set; }
    public Topic Topic { get; set; }
    public RequestStatus RequestStatus { get; set; }
    public ProgressStatus ProgressStatus { get; set; }

    // Unshadowed Ids
    public Guid SessionTypeId { get; set; }
    public Guid MeetingId { get; set; }
    public Guid TopicId { get; set; }
    public Guid RequestStatusId { get; set; }
    public Guid ProgressStatusId { get; set; }
}
