using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;

public class ApplicationUserCreateRequestModel : ICreateRequestModel
{
    public string Email { get; set; }
    public string UserName { get; set; }
}
