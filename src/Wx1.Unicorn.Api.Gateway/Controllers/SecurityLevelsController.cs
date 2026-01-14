using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Api.Gateway.Controllers.Base;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Shared.Extensions;

namespace Wx1.Unicorn.Api.Gateway.Controllers
{
    public class SecurityLevelsController : PassThroughController<SecurityLevelDto>
    {
        public SecurityLevelsController(IPmApiService pmApiService)
            : base(pmApiService, "api/securitylevels")
        {
        }

        [HttpGet("{id:guid}/Meetings")]
        public async Task<IActionResult> GetAllMeetingsOfSecurityLevel(Guid id) =>
            await GetSubEndpoint<IEnumerable<MeetingDto>>(id, "Meetings");
    }
}
