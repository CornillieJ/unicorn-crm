using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;

public class HistoryTypeCreateRequestModel : ICreateRequestModel
{
    public string Name { get; set; }
    public string Description { get; set; }
}
