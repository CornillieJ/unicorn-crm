using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Gateway.Controllers.Base;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Gateway.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Extensions;

namespace Wx1.Unicorn.Api.Gateway.Controllers
{
    [ApiController]
    [Route("api/historytypes")]
    public class HistoryTypesController : CrmPassThroughController<HistoryTypeDto>
    {
        private readonly IHistoryTypesService _service;

        public HistoryTypesController(
            ICrmApiService apiService,
            IHistoryTypesService historytypesService
        )
            : base(apiService, "api/historytypes")
        {
            _service = historytypesService;
        }

        [HttpGet("{id:guid}/Histories")]
        public async Task<IActionResult> GetAllHistoriesOfType(Guid id)
        {
            var result = await _service.GetHistoriesOfTypeAsync<IEnumerable<HistoryDto>>(
                EndpointUrl,
                id
            );
            return result.ToActionResult(this, x => Ok(x));
        }
    }
}
