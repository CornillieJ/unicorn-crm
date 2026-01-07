using Wx1.Unicorn.Api.Gateway.Core.Entities;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces
{
    public interface ILogisticProgressStatusService
    {
        Task<ResultModel<IEnumerable<LogisticProgressStatus>>> GetAllAsync();
        Task<ResultModel<LogisticProgressStatus>> GetByIdAsync(Guid id);
        Task<ResultModel<IEnumerable<LogisticProgressStatus>>> GetByIdsAsync(IEnumerable<Guid> id);
        Task<ResultModel<LogisticProgressStatus>> CreateNewAsync(ICreateRequestModel requestModel);
        Task<ResultModel<LogisticProgressStatus>> UpdateAsync(IUpdateRequestModel requestModel);
        Task<ResultModel<bool>> DeleteAsync(Guid id);
        Task<ResultModel<bool>> DoesEntityExistAsync(Guid? id);
    }
}
