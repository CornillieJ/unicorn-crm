using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Shared.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Crm.Core.Services.Interfaces
{
    public interface IPointsOfContactService : IHasCrud<PointOfContact>
    {
        Task<ResultModel<Department>> GetDepartmentById(Guid id);
    }
}
