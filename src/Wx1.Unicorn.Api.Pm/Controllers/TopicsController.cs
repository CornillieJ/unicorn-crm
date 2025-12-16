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
    public class TopicsController : CrudController<Topic, TopicDto, ITopicsService>
    {
        private readonly IMeetingsService _meetingsService;
        private readonly IProjectsService _projectsService;
        private readonly ISessionsService _sessionsService;

        public TopicsController(
            ITopicsService service,
            IMeetingsService meetingsService,
            IProjectsService projectsService,
            ISessionsService sessionsService,
            IMapper mapper
        )
            : base(service, mapper)
        {
            _meetingsService = meetingsService;
            _projectsService = projectsService;
            _sessionsService = sessionsService;
        }

        [HttpGet("{id:guid}/meetings")]
        public async Task<IActionResult> GetMeetingsWithTopic(Guid id)
        {
            var topicResult = await Service.GetByIdAsync(id);
            if (!topicResult.IsSuccess)
                return topicResult.ToActionResult(this, null);

            var meetingIds = topicResult.Data.Meetings?.Select(m => m.Id) ?? [];
            var meetingsResult = await _meetingsService.GetByIdsAsync(meetingIds);

            return meetingsResult.ToActionResult(
                this,
                m => Ok(Mapper.Map<IEnumerable<Meeting>, IEnumerable<MeetingDto>>(m))
            );
        }

        [HttpGet("{id:guid}/projects")]
        public async Task<IActionResult> GetProjectsWithTopic(Guid id)
        {
            var topicResult = await Service.GetByIdAsync(id);
            if (!topicResult.IsSuccess)
                return topicResult.ToActionResult(this, null);

            var projectIds = topicResult.Data.Projects?.Select(p => p.Id) ?? [];
            var projectsResult = await _projectsService.GetByIdsAsync(projectIds);

            return projectsResult.ToActionResult(
                this,
                p => Ok(Mapper.Map<IEnumerable<Project>, IEnumerable<ProjectDto>>(p))
            );
        }

        [HttpGet("{id:guid}/sessions")]
        public async Task<IActionResult> GetSessionsWithTopic(Guid id)
        {
            var topicResult = await Service.GetByIdAsync(id);
            if (!topicResult.IsSuccess)
                return topicResult.ToActionResult(this, null);

            var sessionIds = topicResult.Data.Sessions?.Select(p => p.Id) ?? [];
            var sessionsResult = await _sessionsService.GetByIdsAsync(sessionIds);

            return sessionsResult.ToActionResult(
                this,
                s => Ok(Mapper.Map<IEnumerable<Session>, IEnumerable<SessionDto>>(s))
            );
        }
    }
}
