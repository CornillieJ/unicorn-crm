using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Api.Gateway.Controllers.Base;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Shared.Extensions;

namespace Wx1.Unicorn.Api.Gateway.Controllers
{
    public class RequestStatusesController : PassThroughController<RequestStatusDto>
    {
        public RequestStatusesController(IPmApiService pmApiService)
            : base(pmApiService, "api/requeststatuses")
        {
        }

        [HttpGet("{id:guid}/Events")]
        public async Task<IActionResult> GetAllEventsByRequestStatus(Guid id) =>
            await GetSubEndpoint<IEnumerable<EventDto>>(id, "Events");

        [HttpGet("{id:guid}/Projects")]
        public async Task<IActionResult> GetAllProjectsByRequestStatus(Guid id) =>
            await GetSubEndpoint<IEnumerable<ProjectDto>>(id, "Projects");

        [HttpGet("{id:guid}/Meetings")]
        public async Task<IActionResult> GetAllMeetingsByRequestStatus(Guid id) =>
            await GetSubEndpoint<IEnumerable<MeetingDto>>(id, "Meetings");

        [HttpGet("{id:guid}/Sessions")]
        public async Task<IActionResult> GetAllSessionsByRequestStatus(Guid id) =>
            await GetSubEndpoint<IEnumerable<SessionDto>>(id, "Sessions");
    }
}
