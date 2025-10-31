using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;

public class CountryCreateRequestModel : ICreateRequestModel
{
    public string Name { get; set; }
    public string Abbreviation { get; set; }
}
