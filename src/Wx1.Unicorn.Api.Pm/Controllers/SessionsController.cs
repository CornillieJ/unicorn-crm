using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Api.Pm.Controllers.Base;
using Wx1.Unicorn.Api.Pm.Core.Entities;
using Wx1.Unicorn.Api.Pm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Extensions;

namespace Wx1.Unicorn.Api.Pm.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SessionsController : CrudController<Session, SessionDto, ISessionsService>
    {
        private readonly ITopicsService _topicsService;
        private readonly IMeetingsService _meetingsService;

        public SessionsController(
            ISessionsService service,
            ITopicsService topicsService,
            IMeetingsService meetingsService,
            IMapper mapper
        )
            : base(service, mapper)
        {
            _topicsService = topicsService;
            _meetingsService = meetingsService;
        }

        [HttpGet("{id:guid}/Topics")]
        public async Task<IActionResult> GetTopicBySession(System.Guid id, Guid sessionId)
        {
            var sessionResult = await Service.GetByIdAsync(sessionId);
            if (!sessionResult.IsSuccess)
                return sessionResult.ToActionResult(this, null);

            var topicId = sessionResult.Data.TopicId;
            if (topicId == Guid.Empty)
                return Ok();

            var topicResult = await _topicsService.GetByIdAsync(topicId);
            return topicResult.ToActionResult(this, t => Ok(Mapper.Map<Topic, TopicDto>(t)));
        }

        [HttpGet("{id:guid}/Meetings")]
        public async Task<IActionResult> GetMeetingsBySession(System.Guid id, Guid sessionId)
        {
            var sessionResult = await Service.GetByIdAsync(sessionId);
            if (!sessionResult.IsSuccess)
                return sessionResult.ToActionResult(this, null);

            var meetingId = sessionResult.Data.MeetingId;
            if (meetingId == Guid.Empty)
                return Ok();

            var meetingResult = await _meetingsService.GetByIdAsync(meetingId);
            return meetingResult.ToActionResult(this, m => Ok(Mapper.Map<Meeting, MeetingDto>(m)));
        }
    }
}
