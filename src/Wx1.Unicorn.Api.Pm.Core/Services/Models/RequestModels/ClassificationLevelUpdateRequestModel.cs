using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;

namespace Wx1.Unicorn.Api.Pm.Core.Services.Models.RequestModels;

public class ClassificationLevelUpdateRequestModel
    : ClassificationLevelCreateRequestModel,
        IUpdateRequestModel
{
    public Guid Id { get; set; }
}
