using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;

namespace Wx1.Unicorn.Api.Pm.Core.Services.Models.RequestModels;

public class ClassificationLevelCreateRequestModel : ICreateRequestModel
{
    public string Name { get; set; }
    public string Description { get; set; }
}
