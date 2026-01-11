using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Api.Gateway.Controllers.Base;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Shared.Extensions;

namespace Wx1.Unicorn.Api.Gateway.Controllers
{
    public class EventsController : PassThroughController<EventDto>
    {
        private readonly IEventService _eventService;

        public EventsController(IApiService apiService, IEventService eventService)
            : base(apiService, "api/events")
        {
            _eventService = eventService;
        }

        [HttpGet("{id}/project")]
        public async Task<IActionResult> GetProjectByEventId(Guid id)
        {
            var result = await _eventService.GetProjectByEventId(id);
            return result.ToActionResult(this, project => Ok(project));
        }
    }
}
