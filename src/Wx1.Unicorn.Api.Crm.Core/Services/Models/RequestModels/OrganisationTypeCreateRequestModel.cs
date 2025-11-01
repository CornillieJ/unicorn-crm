using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;

public class OrganisationTypeCreateRequestModel : ICreateRequestModel
{
    public string Name { get; set; }
    public string Description { get; set; }
}
