using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Services.Models.RequestModels;

public class DepartmentUpdateRequestModel : DepartmentCreateRequestModel, IUpdateRequestModel
{
    public Guid Id { get; set; }
}
