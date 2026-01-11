using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Api.Gateway.Controllers.Base;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Gateway.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Extensions;

namespace Wx1.Unicorn.Api.Gateway.Controllers
{
    [ApiController]
    [Route("api/requeststatuses")]
    public class RequestStatusesController : PmPassThroughController<RequestStatusDto>
    {
        private readonly IRequestStatusesService _service;

        public RequestStatusesController(
            IPmApiService apiService,
            IRequestStatusesService requestStatusService
        )
            : base(apiService, "api/requeststatuses")
        {
            _service = requestStatusService;
        }

        [HttpGet("{id:guid}/Events")]
        public async Task<IActionResult> GetAllEventsByRequestStatus(Guid id)
        {
            var result = await _service.GetEventsByRequestStatusAsync<IEnumerable<EventDto>>(
                EndpointUrl,
                id
            );
            return result.ToActionResult(this, x => Ok(x));
        }

        [HttpGet("{id:guid}/Projects")]
        public async Task<IActionResult> GetAllProjectsByRequestStatus(Guid id)
        {
            var result = await _service.GetProjectsByRequestStatusAsync<IEnumerable<ProjectDto>>(
                EndpointUrl,
                id
            );
            return result.ToActionResult(this, x => Ok(x));
        }

        [HttpGet("{id:guid}/Meetings")]
        public async Task<IActionResult> GetAllMeetingsByRequestStatus(Guid id)
        {
            var result = await _service.GetMeetingsByRequestStatusAsync<IEnumerable<MeetingDto>>(
                EndpointUrl,
                id
            );
            return result.ToActionResult(this, x => Ok(x));
        }

        [HttpGet("{id:guid}/Sessions")]
        public async Task<IActionResult> GetAllSessionsByRequestStatus(Guid id)
        {
            var result = await _service.GetSessionsByRequestStatusAsync<IEnumerable<SessionDto>>(
                EndpointUrl,
                id
            );
            return result.ToActionResult(this, x => Ok(x));
        }
    }
}
