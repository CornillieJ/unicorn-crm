using Wx1.Unicorn.Api.Gateway.Core.Entities;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Base;
using Wx1.Unicorn.Api.Gateway.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Gateway.Core.Services
{
    public class LocationsService : BaseService<Location>, ILocationsService
    {
        public Task<ResultModel<Location>> CreateNewAsync(ICreateRequestModel requestModel)
        {
            throw new NotImplementedException();
        }

        public Task<ResultModel<Location>> UpdateAsync(IUpdateRequestModel requestModel)
        {
            throw new NotImplementedException();
        }
    }
}
