using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Gateway.Controllers.Base;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;

namespace Wx1.Unicorn.Api.Gateway.Controllers
{
    public class HistoriesController : PassThroughController<HistoryDto>
    {
        public HistoriesController(IApiService apiService)
        : base(apiService, "api/histories") { }
    }
}
