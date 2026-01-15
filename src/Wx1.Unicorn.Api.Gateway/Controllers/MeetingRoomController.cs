using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Api.Gateway.Controllers.Base;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Shared.Extensions;

namespace Wx1.Unicorn.Api.Gateway.Controllers
{
    public class MeetingRoomController : PassThroughController<MeetingRoomDto>
    {
        public MeetingRoomController(IPmApiService apiService)
            : base(apiService, "api/meetingrooms") { }

        [HttpGet("{id:guid}/Meetings")]
        public async Task<IActionResult> GetAllMeetingsWithinMeetingRoom(Guid id) =>
            await GetSubEndpoint<IEnumerable<MeetingDto>>(id, "Meetings");

        [HttpGet("{id:guid}/Meetings/on-date/{dateTime:datetime}")]
        public async Task<IActionResult> GetAllMeetingsWithinMeetingRoomOnDate(
            Guid id,
            System.DateTime dateTime,
            DateTime date
        ) => await GetSubEndpoint<IEnumerable<MeetingDto>>(id, $"Meetings/On-date/{date}");
    }
}
