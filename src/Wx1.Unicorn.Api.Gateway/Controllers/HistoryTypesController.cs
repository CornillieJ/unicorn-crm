using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Gateway.Controllers.Base;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;

namespace Wx1.Unicorn.Api.Gateway.Controllers
{
    public class HistoryTypesController : PassThroughController<HistoryTypeDto>
    {
        public HistoryTypesController(ICrmApiService crmApiService)
            : base(crmApiService, "api/historytypes")
        {
        }

        [HttpGet("{id:guid}/Histories")]
        public async Task<IActionResult> GetHistoriesOfHistoryType(Guid id) =>
            await GetSubEndpoint<IEnumerable<HistoryDto>>(id, "Histories");
    }
}
