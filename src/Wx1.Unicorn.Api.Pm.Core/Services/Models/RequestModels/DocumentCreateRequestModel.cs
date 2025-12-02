using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;

namespace Wx1.Unicorn.Api.Pm.Core.Services.Models.RequestModels;

public class DocumentCreateRequestModel : ICreateRequestModel
{
    public string Name { get; set; }
    public string DocumentUrl { get; set; }
    public string ContentType { get; set; }
    public string Description { get; set; }
    
    // navigation ids
    public Guid TypeId { get; set; }
    public IEnumerable<Guid>? ProjectIds { get; set; }
    public IEnumerable<Guid>? MeetingIds { get; set; }
}
