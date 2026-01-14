using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Api.Gateway.Controllers.Base;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Shared.Extensions;

namespace Wx1.Unicorn.Api.Gateway.Controllers
{
    public class SessionTypesController : PassThroughController<SessionTypeDto>
    {
        public SessionTypesController(IPmApiService pmApiService)
            : base(pmApiService, "api/sessiontypes")
        {
        }

        [HttpGet("{id:guid}/Sessions")]
        public async Task<IActionResult> GetAllSessionsOfType(Guid id) =>
            await GetSubEndpoint<IEnumerable<SessionDto>>(id, "Sessions");
    }
}
