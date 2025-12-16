using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Shared.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Crm.Core.Services.Interfaces
{
    public interface IServicesService : IHasCrud<Service>
    {
        Task<ResultModel<IEnumerable<Service>>> GetByAmenityIds(IEnumerable<Guid> amenityIds);
        Task<ResultModel<IEnumerable<Service>>> GetByAmenityId(Guid id);
    }
}
