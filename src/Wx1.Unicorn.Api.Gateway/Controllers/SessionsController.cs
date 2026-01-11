using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Api.Gateway.Controllers.Base;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Gateway.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Extensions;

namespace Wx1.Unicorn.Api.Gateway.Controllers
{
    [ApiController]
    [Route("api/sessions")]
    public class SessionsController : PmPassThroughController<SessionDto>
    {
        private readonly ISessionsService _service;

        public SessionsController(IPmApiService apiService, ISessionsService sessionsService)
            : base(apiService, "api/sessions")
        {
            _service = sessionsService;
        }

        [HttpGet("{id:guid}/Topics")]
        public async Task<IActionResult> GetAllTopicsWithinSession(Guid id)
        {
            var result = await _service.GetTopicsWithinSessionAsync<IEnumerable<TopicDto>>(
                EndpointUrl,
                id
            );
            return result.ToActionResult(this, x => Ok(x));
        }

        [HttpGet("{id:guid}/Meetings")]
        public async Task<IActionResult> GetAllMeetingsWithinSession(Guid id)
        {
            var result = await _service.GetMeetingsWithinSessionAsync<IEnumerable<MeetingDto>>(
                EndpointUrl,
                id
            );
            return result.ToActionResult(this, x => Ok(x));
        }
    }
}
