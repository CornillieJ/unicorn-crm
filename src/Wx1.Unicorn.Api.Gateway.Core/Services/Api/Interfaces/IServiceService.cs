using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces
{
    public interface IServiceService
    {
        Task<ResultModel<IEnumerable<ServiceDto>>> GetByAmenityIds(IEnumerable<Guid> amenityIds);
        Task<ResultModel<IEnumerable<ServiceDto>>> GetByAmenityId(Guid id);
    }
}
