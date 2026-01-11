using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Gateway.Controllers.Base;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Gateway.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Extensions;

namespace Wx1.Unicorn.Api.Gateway.Controllers
{
    [ApiController]
    [Route("api/positions")]
    public class PositionsController : CrmPassThroughController<PositionDto>
    {
        private readonly IPositionsService _service;

        public PositionsController(ICrmApiService apiService, IPositionsService positionsService)
            : base(apiService, "api/positions")
        {
            _service = positionsService;
        }

        [HttpGet("{id:guid}/People")]
        public async Task<IActionResult> GetAllPeopleWithPosition(Guid id)
        {
            var result = await _service.GetPeopleWithinPositionAsync<IEnumerable<PersonDto>>(
                EndpointUrl,
                id
            );
            return result.ToActionResult(this, x => Ok(x));
        }
    }
}
