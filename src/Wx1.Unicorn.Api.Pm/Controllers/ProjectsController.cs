using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Api.Pm.Controllers.Base;
using Wx1.Unicorn.Api.Pm.Core.Entities;
using Wx1.Unicorn.Api.Pm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Extensions;

namespace Wx1.Unicorn.Api.Pm.Controllers
{
    public class ProjectsController : CrudController<Project, ProjectDto, IProjectsService>
    {
        private readonly IEventService _eventService;
        private readonly ITopicsService _topicsService;
        private readonly IDocumentsService _documentsService;
        private readonly IMeetingsService _meetingsService;

        public ProjectsController(
            IProjectsService service,
            IEventService eventService,
            ITopicsService topicsService,
            IDocumentsService documentsService,
            IMeetingsService meetingsService,
            IMapper mapper
        )
            : base(service, mapper)
        {
            _eventService = eventService;
            _topicsService = topicsService;
            _documentsService = documentsService;
            _meetingsService = meetingsService;
        }

        [HttpGet("{id:guid}/Events")]
        public async Task<IActionResult> GetEventsWithProject(Guid id)
        {
            var projectResult = await Service.GetByIdAsync(id);
            if (!projectResult.IsSuccess)
                return projectResult.ToActionResult(this, Ok);

            var eventIds = projectResult.Data.Events?.Select(e => e.Id).ToList() ?? [];
            var eventResult = await _eventService.GetByIdsAsync(eventIds);

            return eventResult.ToActionResult(
                this,
                e => Ok(Mapper.Map<IEnumerable<Event>, IEnumerable<EventDto>>(e))
            );
        }

        [HttpGet("{id:guid}/Topics")]
        public async Task<IActionResult> GetTopicsWithProject(Guid id)
        {
            var projectResult = await Service.GetByIdAsync(id);
            if (!projectResult.IsSuccess)
                return projectResult.ToActionResult(this, Ok);

            var topicIds = projectResult.Data.Topics?.Select(e => e.Id).ToList() ?? [];
            var topicResult = await _eventService.GetByIdsAsync(topicIds);

            return topicResult.ToActionResult(
                this,
                t => Ok(Mapper.Map<IEnumerable<Event>, IEnumerable<EventDto>>(t))
            );
        }

        [HttpGet("{id:guid}/Documents")]
        public async Task<IActionResult> GetDocumentsWithProject(Guid id)
        {
            var projectResult = await Service.GetByIdAsync(id);
            if (!projectResult.IsSuccess)
                return projectResult.ToActionResult(this, Ok);

            var documentIds = projectResult.Data.Documents?.Select(e => e.Id).ToList() ?? [];
            var documentResult = await _eventService.GetByIdsAsync(documentIds);

            return documentResult.ToActionResult(
                this,
                d => Ok(Mapper.Map<IEnumerable<Event>, IEnumerable<EventDto>>(d))
            );
        }

        [HttpGet("{id:guid}/Meetings")]
        public async Task<IActionResult> GetMeetingsWithProject(Guid id)
        {
            var projectResult = await Service.GetByIdAsync(id);
            if (!projectResult.IsSuccess)
                return projectResult.ToActionResult(this, Ok);

            var eventIds = projectResult.Data.Events?.Select(e => e.Id).ToList() ?? [];
            var eventResult = await _eventService.GetByIdsAsync(eventIds);
            if (!eventResult.IsSuccess)
                return eventResult.ToActionResult(this, Ok);

            var meetingIds =
                eventResult
                    .Data.SelectMany(e => e.Meetings ?? Enumerable.Empty<Meeting>())
                    .Select(m => m.Id)
                    .Distinct()
                    .ToList()
                ?? [];
            var meetingResult = await _eventService.GetByIdsAsync(meetingIds);

            return meetingResult.ToActionResult(
                this,
                m => Ok(Mapper.Map<IEnumerable<Event>, IEnumerable<EventDto>>(m))
            );
        }
    }
}
