using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;

public class LicensePlateCreateRequestModel : ICreateRequestModel
{
    public string Plate { get; set; }
    public IEnumerable<Guid> PeopleIds { get; set; }
    public IEnumerable<Guid> DepartmentIds { get; set; }
}
