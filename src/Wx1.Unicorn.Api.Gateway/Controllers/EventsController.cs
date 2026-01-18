using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Api.Gateway.Controllers.Base;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Gateway.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Gateway.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Gateway.Extensions;
using Wx1.Unicorn.Api.Shared.Extensions;

namespace Wx1.Unicorn.Api.Gateway.Controllers
{
    public class EventsController : PassThroughController<EventDto>
    {
        private readonly IPeopleService _peopleService;

        public EventsController(IPmApiService pmApiService, IPeopleService peopleService)
            : base(pmApiService, "api/events")
        {
            _peopleService = peopleService;
        }

        [HttpGet("{id:guid}/Project")]
        public async Task<IActionResult> GetProjectByEventId(Guid id) =>
            await GetSubEndpoint<ProjectDto>(id, "Project");

        [HttpGet("{id:guid}/People")]
        public async Task<IActionResult> GetPeopleWithEvent(Guid id)
        {
            var eventResult = await ApiService.GetAsync<EventDto>(EndpointUrl, id);
            if (!eventResult.IsSuccess)
                return eventResult.ToActionResult(this, _ => NoContent());

            var peopleResult = await _peopleService.GetPeopleWithEvent(
                (EventRequestModel)eventResult.Data.ToRequestModel()
            );
            return peopleResult.ToActionResult(this, x => Ok(x));
        }
    }
}
