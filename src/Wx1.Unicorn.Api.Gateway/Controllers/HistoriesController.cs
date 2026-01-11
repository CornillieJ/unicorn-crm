using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Gateway.Controllers.Base;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using RouteAttribute = Microsoft.AspNetCore.Mvc.RouteAttribute;

namespace Wx1.Unicorn.Api.Gateway.Controllers
{
    [ApiController]
    [Route("api/histories")]
    public class HistoriesController : CrmPassThroughController<HistoryDto>
    {
        public HistoriesController(ICrmApiService apiService)
            : base(apiService, "api/histories") { }
    }
}
