using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Api.Gateway.Controllers.Base;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Gateway.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Extensions;

namespace Wx1.Unicorn.Api.Gateway.Controllers
{
    [ApiController]
    [Route("api/meetingrooms")]
    public class MeetingRoomController : PmPassThroughController<MeetingRoomDto>
    {
        private readonly IMeetingRoomsService _service;

        public MeetingRoomController(
            IPmApiService apiService,
            IMeetingRoomsService meetingRoomsService
        )
            : base(apiService, "api/meetingrooms")
        {
            _service = meetingRoomsService;
        }

        [HttpGet("{id:guid}/Meetings")]
        public async Task<IActionResult> GetAllMeetingsWithinMeetingRoom(Guid id)
        {
            var result = await _service.GetMeetingsWithinMeetingRoomAsync<IEnumerable<MeetingDto>>(
                EndpointUrl,
                id
            );
            return result.ToActionResult(this, x => Ok(x));
        }

        [HttpGet("{id:guid}/Meeting/On-date/{date:datetime}")]
        public async Task<IActionResult> GetAllProjectsWithinTopic(Guid id, DateTime date)
        {
            var result = await _service.GetMeetingWithinMeetingRoomOnDateAsync<
                IEnumerable<MeetingDto>
            >(EndpointUrl, id, date);
            return result.ToActionResult(this, x => Ok(x));
        }
    }
}
