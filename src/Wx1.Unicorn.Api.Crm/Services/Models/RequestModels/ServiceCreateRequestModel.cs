using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Services.Models.RequestModels;

public class ServiceCreateRequestModel : ICreateRequestModel
{
    public string Name { get; set; }
    public string Address { get; set; }
    public Guid CountryId { get; set; }
}
