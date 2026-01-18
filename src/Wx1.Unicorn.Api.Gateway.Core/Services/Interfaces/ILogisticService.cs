using Wx1.Unicorn.Api.Gateway.Core.Entities;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Gateway.Core.Services.Interfaces
{
    public interface ILogisticService
    {
        Task<ResultModel<IEnumerable<Logistic>>> GetLogisticsForService(Guid serviceId);
        Task<ResultModel<IEnumerable<Logistic>>> GetLogisticsByTypeId(Guid logisticTypeId);
    }
}
