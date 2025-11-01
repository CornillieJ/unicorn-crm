using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;

public class AmenityUpdateRequestModel : AmenityCreateRequestModel, IUpdateRequestModel
{
    public Guid Id { get; set; }
}
