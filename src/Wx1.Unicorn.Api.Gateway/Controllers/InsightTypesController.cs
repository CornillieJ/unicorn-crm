using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Gateway.Controllers.Base;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Shared.Extensions;

namespace Wx1.Unicorn.Api.Gateway.Controllers
{
    public class InsightTypesController : PassThroughController<InsightTypeDto>
    {
        public InsightTypesController(ICrmApiService crmApiService)
            : base(crmApiService, "api/insighttypes")
        {
        }

        [HttpGet("{id:guid}/Insights")]
        public async Task<IActionResult> GetAllInsightsOfType(Guid id) =>
            await GetSubEndpoint<IEnumerable<InsightDto>>(id, "Insights");
    }
}
