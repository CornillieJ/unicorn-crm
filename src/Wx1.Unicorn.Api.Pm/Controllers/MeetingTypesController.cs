using MapsterMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Api.Pm.Controllers.Base;
using Wx1.Unicorn.Api.Pm.Core.Entities;
using Wx1.Unicorn.Api.Pm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Extensions;

namespace Wx1.Unicorn.Api.Pm.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MeetingTypesController
        : CrudController<MeetingType, MeetingTypeDto, IMeetingTypesService>
    {
        private readonly IMeetingsService _meetingsService;

        public MeetingTypesController(IMeetingsService meetingsService, IMapper mapper)
            : base(meetingsService.Types, mapper)
        {
            _meetingsService = meetingsService;
        }

        [HttpGet("{id:guid}/Meetings")]
        public async Task<IActionResult> GetMeetingsWithType(Guid id)
        {
            var typeResult = await _meetingsService.Types.GetByIdAsync(id);
            if (!typeResult.IsSuccess)
                return typeResult.ToActionResult(this, null);
            var meetingIds = typeResult.Data.Meetings?.Select(m => m.Id) ?? [];

            var result = await _meetingsService.GetByIdsAsync(meetingIds);
            return result.ToActionResult(
                this,
                m => Ok(Mapper.Map<IEnumerable<Meeting>, IEnumerable<MeetingDto>>(m))
            );
        }
    }
}
