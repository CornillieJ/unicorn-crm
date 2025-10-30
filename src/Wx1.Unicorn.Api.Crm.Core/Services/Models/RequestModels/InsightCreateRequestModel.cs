using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;

public class InsightCreateRequestModel : ICreateRequestModel
{
    public string Content { get; set; }
    public Guid PersonId { get; set; }
    public Guid TypeId { get; set; }
}
