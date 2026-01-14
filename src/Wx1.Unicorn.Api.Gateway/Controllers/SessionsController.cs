using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Api.Gateway.Controllers.Base;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Shared.Extensions;

namespace Wx1.Unicorn.Api.Gateway.Controllers
{
    public class SessionsController : PassThroughController<SessionDto>
    {
        public SessionsController(IPmApiService pmApiService)
            : base(pmApiService, "api/sessions")
        {
        }

        [HttpGet("{id:guid}/Topics")]
        public async Task<IActionResult> GetAllTopicsWithinSession(Guid id) =>
            await GetSubEndpoint<IEnumerable<TopicDto>>(id, "Topics");

        [HttpGet("{id:guid}/Meetings")]
        public async Task<IActionResult> GetAllMeetingsWithinSession(Guid id) =>
            await GetSubEndpoint<IEnumerable<MeetingDto>>(id, "Meetings");
    }
}
