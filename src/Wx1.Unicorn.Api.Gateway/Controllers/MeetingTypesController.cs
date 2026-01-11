using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Api.Gateway.Controllers.Base;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Gateway.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Extensions;

namespace Wx1.Unicorn.Api.Gateway.Controllers
{
    [ApiController]
    [Route("api/meetingtypes")]
    public class MeetingTypesController : PmPassThroughController<MeetingTypeDto>
    {
        private readonly IMeetingTypesService _service;

        public MeetingTypesController(
            IPmApiService apiService,
            IMeetingTypesService meetingtypesService
        )
            : base(apiService, "api/meetingtypes")
        {
            _service = meetingtypesService;
        }

        [HttpGet("{id:guid}/Meetings")]
        public async Task<IActionResult> GetAllMeetingsOfType(Guid id)
        {
            var result = await _service.GetMeetingsOfTypeAsync<IEnumerable<MeetingDto>>(
                EndpointUrl,
                id
            );
            return result.ToActionResult(this, x => Ok(x));
        }
    }
}
