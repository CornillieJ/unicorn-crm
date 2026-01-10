using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces
{
    public interface IDepartmentService
    {
        Task<ResultModel<IEnumerable<Department>>> GetAllAsync();
        Task<ResultModel<Department>> GetByIdAsync(Guid id);
        Task<ResultModel<IEnumerable<Department>>> GetByIdsAsync(IEnumerable<Guid> id);
        Task<ResultModel<Department>> CreateNewAsync(ICreateRequestModel requestModel);
        Task<ResultModel<Department>> UpdateAsync(IUpdateRequestModel requestModel);
        Task<ResultModel<bool>> DeleteAsync(Guid id);
    }
}
