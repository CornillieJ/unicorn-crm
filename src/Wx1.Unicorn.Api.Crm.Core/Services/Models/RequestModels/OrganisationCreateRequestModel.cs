using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;

public class OrganisationCreateRequestModel : ICreateRequestModel
{
    public string Name { get; set; }
    public string Description { get; set; }
    public Guid TypeId { get; set; }
    public Guid? CountryId { get; set; }
    public IEnumerable<Guid> DepartmentIds { get; set; }
}
