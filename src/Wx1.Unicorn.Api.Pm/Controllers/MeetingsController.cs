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
    public class MeetingsController : CrudController<Meeting, MeetingDto, IMeetingsService>
    {
        private readonly IDocumentsService _documentsService;
        private readonly ISessionsService _sessionService;
        private readonly IMeetingRoomService _meetingRoomService;
        private readonly IEventsService _eventsService;
        private readonly IProjectsService _projectsService;

        public MeetingsController(
            IMeetingsService service,
            IDocumentsService documentsService,
            ISessionsService sessionService,
            IMeetingRoomService meetingRoomService,
            IEventsService eventsService,
            IProjectsService projectsService,
            IMapper mapper
        )
            : base(service, mapper)
        {
            _documentsService = documentsService;
            _sessionService = sessionService;
            _meetingRoomService = meetingRoomService;
            _eventsService = eventsService;
            _projectsService = projectsService;
        }

        [HttpGet("{id:guid}/Documents")]
        public async Task<IActionResult> GetDocumentsByMeetingId(Guid id)
        {
            var meetingResult = await Service.GetByIdAsync(id);
            if (!meetingResult.IsSuccess)
                return meetingResult.ToActionResult(this, null);

            var documentIds = meetingResult.Data.Documents?.Select(d => d.Id).ToList() ?? [];
            var documentResult = await _documentsService.GetByIdsAsync(documentIds);

            return documentResult.ToActionResult(
                this,
                d => Ok(Mapper.Map<IEnumerable<Document>, IEnumerable<DocumentDto>>(d))
            );
        }

        [HttpGet("{id:guid}/Project")]
        public async Task<IActionResult> GetProjectByMeetingId(Guid id)
        {
            var meetingResult = await Service.GetByIdAsync(id);
            if (!meetingResult.IsSuccess)
                return meetingResult.ToActionResult(this, null);

            var projectId = meetingResult.Data.Event?.ProjectId ?? Guid.Empty;

            //Maybe Event is not included. Then get the event separately and get the project from there.
            if (projectId == Guid.Empty)
            {
                var eventId = meetingResult.Data.EventId;
                var eventResult = await _eventsService.GetByIdAsync(eventId);
                if (!eventResult.IsSuccess)
                    return eventResult.ToActionResult(this, null);
                projectId = eventResult.Data.ProjectId;
            }

            var projectResult = await _projectsService.GetByIdAsync(projectId);

            return projectResult.ToActionResult(this, p => Ok(Mapper.Map<Project, ProjectDto>(p)));
        }

        [HttpGet("{id:guid}/Sessions")]
        public async Task<IActionResult> GetSessionsByMeetingId(Guid id)
        {
            var meetingResult = await Service.GetByIdAsync(id);
            if (!meetingResult.IsSuccess)
                return meetingResult.ToActionResult(this, null);

            var sessionIds = meetingResult.Data.Sessions?.Select(d => d.Id).ToList() ?? [];
            var sessionResult = await _sessionService.GetByIdsAsync(sessionIds);

            return sessionResult.ToActionResult(
                this,
                s => Ok(Mapper.Map<IEnumerable<Session>, IEnumerable<SessionDto>>(s))
            );
        }

        [HttpGet("{id:guid}/MeetingRoom")]
        public async Task<IActionResult> GetMeetingRoomByMeetingId(Guid id)
        {
            var meetingResult = await Service.GetByIdAsync(id);
            if (!meetingResult.IsSuccess)
                return meetingResult.ToActionResult(this, null);

            var roomId = meetingResult.Data.MeetingRoomId;
            if (roomId is null || roomId == Guid.Empty)
                return Ok();

            var roomResult = await _meetingRoomService.GetByIdAsync(roomId.Value);

            return roomResult.ToActionResult(
                this,
                r => Ok(Mapper.Map<MeetingRoom, MeetingRoomDto>(r))
            );
        }

        [HttpGet("/on-date/{dateTime:datetime}")]
        public async Task<IActionResult> GetMeetingsAtDate(Guid id, DateTime dateTime)
        {
            var result = await Service.GetByDateAsync(dateTime);
            return result.ToActionResult(
                this,
                m => Ok(Mapper.Map<IEnumerable<Meeting>, IEnumerable<MeetingDto>>(m))
            );
        }
    }
}
