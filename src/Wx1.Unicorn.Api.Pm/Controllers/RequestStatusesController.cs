using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Api.Pm.Controllers.Base;
using Wx1.Unicorn.Api.Pm.Core.Entities;
using Wx1.Unicorn.Api.Pm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Extensions;

namespace Wx1.Unicorn.Api.Pm.Controllers
{
    public class RequestStatusesController
        : CrudController<RequestStatus, RequestStatusDto, IRequestStatusService>
    {
        private readonly IEventsService _eventsService;
        private readonly IProjectsService _projectsService;
        private readonly IDocumentsService _documentsService;
        private readonly IMeetingsService _meetingsService;
        private readonly ISessionsService _sessionsService;

        public RequestStatusesController(
            IRequestStatusService requestStatusService,
            IEventsService eventsService,
            IProjectsService projectsService,
            IDocumentsService documentsService,
            IMeetingsService meetingsService,
            ISessionsService sessionsService,
            IMapper mapper
        )
            : base(requestStatusService, mapper)
        {
            _eventsService = eventsService;
            _projectsService = projectsService;
            _documentsService = documentsService;
            _meetingsService = meetingsService;
            _sessionsService = sessionsService;
        }

        [HttpGet("{id:guid}/Events")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetEventsWithRequestStatus(Guid id)
        {
            var typeResult = await Service.GetByIdAsync(id);
            if (!typeResult.IsSuccess)
                return typeResult.ToActionResult(this, null);

            var eventIds = typeResult.Data.Events?.Select(d => d.Id) ?? [];

            var result = await _eventsService.GetByIdsAsync(eventIds);
            return result.ToActionResult(
                this,
                d => Ok(Mapper.Map<IEnumerable<Event>, IEnumerable<EventDto>>(d))
            );
        }

        [HttpGet("{id:guid}/Projects")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetProjectsWithRequestStatus(Guid id)
        {
            var typeResult = await Service.GetByIdAsync(id);
            if (!typeResult.IsSuccess)
                return typeResult.ToActionResult(this, null);

            var projectIds = typeResult.Data.Projects?.Select(d => d.Id) ?? [];

            var result = await _projectsService.GetByIdsAsync(projectIds);
            return result.ToActionResult(
                this,
                d => Ok(Mapper.Map<IEnumerable<Project>, IEnumerable<ProjectDto>>(d))
            );
        }

        [HttpGet("{id:guid}/Meetings")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetMeetingsWithRequestStatus(Guid id)
        {
            var typeResult = await Service.GetByIdAsync(id);
            if (!typeResult.IsSuccess)
                return typeResult.ToActionResult(this, null);

            var meetingIds = typeResult.Data.Meetings?.Select(d => d.Id) ?? [];

            var result = await _meetingsService.GetByIdsAsync(meetingIds);
            return result.ToActionResult(
                this,
                d => Ok(Mapper.Map<IEnumerable<Meeting>, IEnumerable<MeetingDto>>(d))
            );
        }

        [HttpGet("{id:guid}/Sessions")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetSessionsWithRequestStatus(Guid id)
        {
            var typeResult = await Service.GetByIdAsync(id);
            if (!typeResult.IsSuccess)
                return typeResult.ToActionResult(this, null);

            var sessionIds = typeResult.Data.Sessions?.Select(d => d.Id) ?? [];

            var result = await _sessionsService.GetByIdsAsync(sessionIds);
            return result.ToActionResult(
                this,
                d => Ok(Mapper.Map<IEnumerable<Session>, IEnumerable<SessionDto>>(d))
            );
        }
    }
}
