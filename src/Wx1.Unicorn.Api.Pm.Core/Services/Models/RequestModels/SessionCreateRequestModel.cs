using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;

namespace Wx1.Unicorn.Api.Pm.Core.Services.Models.RequestModels;

public class SessionCreateRequestModel : ICreateRequestModel
{
    public DateTime StartDateTime { get; set; }
    public DateTime EndDateTime { get; set; }
    public Guid SessionTypeId { get; set; }
    public Guid MeetingId { get; set; }
    public Guid TopicId { get; set; }
    public Guid RequestStatusId { get; set; }
    public Guid ProgressStatusId { get; set; }
}
