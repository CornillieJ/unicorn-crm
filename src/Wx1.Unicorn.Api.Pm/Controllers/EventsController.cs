using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Api.Pm.Controllers.Base;
using Wx1.Unicorn.Api.Pm.Core.Entities;
using Wx1.Unicorn.Api.Pm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Extensions;

namespace Wx1.Unicorn.Api.Pm.Controllers
{
    public class EventsController : CrudController<Event, EventDto, IEventsService>
    {
        private readonly IProjectsService _projectsService;

        public EventsController(
            IEventsService service,
            IMapper mapper,
            IProjectsService projectsService
        )
            : base(service, mapper)
        {
            _projectsService = projectsService;
        }

        [HttpGet("by-project/{projectId:guid}")]
        public async Task<IActionResult> GetProjectByEventId(System.Guid projectId, Guid id)
        {
            var eventResult = await Service.GetByIdAsync(id);
            if (!eventResult.IsSuccess)
                return eventResult.ToActionResult(this, Ok);

            var projectId = eventResult.Data.ProjectId;
            var projectResult = await _projectsService.GetByIdAsync(projectId);
            return projectResult.ToActionResult(
                this,
                p => Ok(Mapper.Map<IEnumerable<Project>, IEnumerable<ProjectDto>>(p))
            );
        }
    }
}
