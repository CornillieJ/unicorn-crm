using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;

public class DepartmentCreateRequestModel : ICreateRequestModel
{
    public string Name { get; set; }
    public string Description { get; set; }
    public string Street { get; set; }
    public string Number { get; set; }
    public string PostalCode { get; set; }
    public string City { get; set; }
    public Guid OrganisationId { get; set; }
    public IEnumerable<Guid> PeopleIds { get; set; }
    public IEnumerable<Guid> PointsOfContactIds { get; set; }
    public IEnumerable<Guid> LicensePlateIds { get; set; }
    
}
