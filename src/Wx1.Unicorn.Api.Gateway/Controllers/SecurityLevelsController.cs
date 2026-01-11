using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Api.Gateway.Controllers.Base;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Gateway.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Extensions;

namespace Wx1.Unicorn.Api.Gateway.Controllers
{
    [ApiController]
    [Route("api/securitylevels")]
    public class SecurityLevelsController : PmPassThroughController<SecurityLevelDto>
    {
        private readonly ISecurityLevelsService _service;

        public SecurityLevelsController(
            IPmApiService apiService,
            ISecurityLevelsService securityLevelService
        )
            : base(apiService, "api/securitylevels")
        {
            _service = securityLevelService;
        }

        [HttpGet("{id:guid}/Meetings")]
        public async Task<IActionResult> GetAllMeetingsOfSecurityLevel(Guid id)
        {
            var result = await _service.GetMeetingsWithSecurityLevelAsync<IEnumerable<MeetingDto>>(
                EndpointUrl,
                id
            );
            return result.ToActionResult(this, x => Ok(x));
        }
    }
}
