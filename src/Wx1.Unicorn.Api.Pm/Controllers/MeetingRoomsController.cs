using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Api.Pm.Controllers.Base;
using Wx1.Unicorn.Api.Pm.Core.Entities;
using Wx1.Unicorn.Api.Pm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Extensions;

namespace Wx1.Unicorn.Api.Pm.Controllers;

public class MeetingRoomsController
    : CrudController<MeetingRoom, MeetingRoomDto, IMeetingRoomService>
{
    private readonly IMeetingsService _meetingsService;

    public MeetingRoomsController(IMeetingsService meetingsService, IMapper mapper)
        : base(meetingsService.Rooms, mapper)
    {
        _meetingsService = meetingsService;
    }

    [HttpGet("{id:guid}/Meetings")]
    public async Task<IActionResult> GetMeetingsInRoom(Guid id)
    {
        var roomResult = await Service.GetByIdAsync(id);
        if (!roomResult.IsSuccess)
            return roomResult.ToActionResult(this, null);

        var roomIds = roomResult.Data.Meetings?.Select(m => m.Id) ?? [];
        var meetingsResult = await _meetingsService.GetByIdsAsync(roomIds);
        return meetingsResult.ToActionResult(
            this,
            m => Ok(Mapper.Map<IEnumerable<Meeting>, IEnumerable<MeetingDto>>(m))
        );
    }

    [HttpGet("{id:guid}/Meetings/on-date/{date:datetime}")]
    public async Task<IActionResult> GetMeetingsInRoomAtDate(
        Guid id,
        System.DateTime date,
        DateTime dateTime
    )
    {
        var roomResult = await Service.GetByIdAsync(id);
        if (!roomResult.IsSuccess)
            return roomResult.ToActionResult(this, null);

        var date = dateTime.Date;
        var meetingIds =
            roomResult.Data.Meetings?.Where(m => m.StartDate.Date.Equals(date)).Select(m => m.Id)
            ?? [];

        var meetingsResult = await _meetingsService.GetByIdsAsync(meetingIds);
        return meetingsResult.ToActionResult(
            this,
            m => Ok(Mapper.Map<IEnumerable<Meeting>, IEnumerable<MeetingDto>>(m))
        );
    }
}
