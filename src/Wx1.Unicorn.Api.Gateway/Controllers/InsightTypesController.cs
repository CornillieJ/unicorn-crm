using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Gateway.Controllers.Base;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Gateway.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Extensions;

namespace Wx1.Unicorn.Api.Gateway.Controllers
{
    [ApiController]
    [Route("api/insighttypes")]
    public class InsightTypesController : CrmPassThroughController<InsightTypeDto>
    {
        private readonly IInsightTypesService _service;

        public InsightTypesController(
            ICrmApiService apiService,
            IInsightTypesService insighttypesService
        )
            : base(apiService, "api/insighttypes")
        {
            _service = insighttypesService;
        }

        [HttpGet("{id:guid}/Insights")]
        public async Task<IActionResult> GetAllInsightsOfType(Guid id)
        {
            var result = await _service.GetInsightsOfTypeAsync<IEnumerable<InsightDto>>(
                EndpointUrl,
                id
            );
            return result.ToActionResult(this, x => Ok(x));
        }
    }
}
