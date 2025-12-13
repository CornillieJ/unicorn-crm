using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;

public class PointOfContactCreateRequestModel : ICreateRequestModel
{
    public string Name { get; set; }
    public string EmailAddress { get; set; }
    public string Phone { get; set; }
    public string Mobile { get; set; }
    public Guid DepartmentId { get; set; }
    public Guid? PersonId { get; set; }
}
