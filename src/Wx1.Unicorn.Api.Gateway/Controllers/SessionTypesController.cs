using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Api.Gateway.Controllers.Base;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Gateway.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Extensions;

namespace Wx1.Unicorn.Api.Gateway.Controllers
{
    [ApiController]
    [Route("api/sessiontypes")]
    public class SessionTypesController : PmPassThroughController<SessionTypeDto>
    {
        private readonly ISessionTypesService _service;

        public SessionTypesController(
            IPmApiService apiService,
            ISessionTypesService sessiontypesService
        )
            : base(apiService, "api/sessiontypes")
        {
            _service = sessiontypesService;
        }

        [HttpGet("{id:guid}/Sessions")]
        public async Task<IActionResult> GetAllSessionsOfType(Guid id)
        {
            var result = await _service.GetSessionsOfTypeAsync<SessionDto>(EndpointUrl, id);
            return result.ToActionResult(this, x => Ok(x));
        }
    }
}
