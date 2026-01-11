using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Api.Gateway.Controllers.Base;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Gateway.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Extensions;

namespace Wx1.Unicorn.Api.Gateway.Controllers
{
    [ApiController]
    [Route("api/topics")]
    public class TopicsController : PmPassThroughController<TopicDto>
    {
        private readonly ITopicsService _service;

        public TopicsController(IPmApiService apiService, ITopicsService topicsService)
            : base(apiService, "api/topics")
        {
            _service = topicsService;
        }

        [HttpGet("{id:guid}/Meetings")]
        public async Task<IActionResult> GetAllMeetingsWithinTopic(Guid id)
        {
            var result = await _service.GetMeetingsWithinTopicAsync<IEnumerable<MeetingDto>>(
                EndpointUrl,
                id
            );
            return result.ToActionResult(this, x => Ok(x));
        }

        [HttpGet("{id:guid}/Projects")]
        public async Task<IActionResult> GetAllProjectsWithinTopic(Guid id)
        {
            var result = await _service.GetProjectsWithinTopicAsync<IEnumerable<ProjectDto>>(
                EndpointUrl,
                id
            );
            return result.ToActionResult(this, x => Ok(x));
        }

        [HttpGet("{id:guid}/Sessions")]
        public async Task<IActionResult> GetAllSessionsWithinTopic(Guid id)
        {
            var result = await _service.GetSessionsWithinTopicAsync<IEnumerable<SessionDto>>(
                EndpointUrl,
                id
            );
            return result.ToActionResult(this, x => Ok(x));
        }
    }
}
