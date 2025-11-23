using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;

public class DocumentCreateRequestModel : ICreateRequestModel
{
    public string Name { get; set; }
    public string DocumentUrl { get; set; }
    public string ContentType { get; set; }
    public string Description { get; set; }
    public Guid PersonId { get; set; }
    public Guid TypeId { get; set; }
}
