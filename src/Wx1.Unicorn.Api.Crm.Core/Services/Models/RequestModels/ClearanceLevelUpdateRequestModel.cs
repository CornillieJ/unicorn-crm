using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;

public class ClearanceLevelUpdateRequestModel
    : ClearanceLevelCreateRequestModel,
        IUpdateRequestModel
{
    public Guid Id { get; set; }
}
