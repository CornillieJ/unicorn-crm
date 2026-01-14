using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Api.Gateway.Controllers.Base;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Shared.Extensions;

namespace Wx1.Unicorn.Api.Gateway.Controllers
{
    public class TopicsController : PassThroughController<TopicDto>
    {
        public TopicsController(IPmApiService pmApiService)
            : base(pmApiService, "api/topics")
        {
        }

        [HttpGet("{id:guid}/Meetings")]
        public async Task<IActionResult> GetAllMeetingsWithinTopic(Guid id) =>
            await GetSubEndpoint<IEnumerable<MeetingDto>>(id, "HiMeetingsstories");

        [HttpGet("{id:guid}/Projects")]
        public async Task<IActionResult> GetAllProjectsWithinTopic(Guid id) =>
            await GetSubEndpoint<IEnumerable<ProjectDto>>(id, "Projects");

        [HttpGet("{id:guid}/Sessions")]
        public async Task<IActionResult> GetAllSessionsWithinTopic(Guid id) =>
            await GetSubEndpoint<IEnumerable<SessionDto>>(id, "Sessions");
    }
}
