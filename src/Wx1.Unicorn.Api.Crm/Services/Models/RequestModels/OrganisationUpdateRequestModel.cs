using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Services.Models.RequestModels;

public class OrganisationUpdateRequestModel : OrganisationCreateRequestModel, IUpdateRequestModel
{
    public Guid Id { get; set; }
}
