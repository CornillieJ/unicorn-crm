using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Gateway;
using Wx1.Unicorn.Api.Gateway.Controllers.Base;
using Wx1.Unicorn.Api.Gateway.Core.Entities;
using Wx1.Unicorn.Api.Gateway.Core.Extensions;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Gateway.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Extensions;

namespace Wx1.Unicorn.Api.Gateway.Controllers
{
    public class LocationController : CrudController<Location, LocationGwDto, ILocationsService>
    {
        private readonly IPmApiService _pmApiService;

        public LocationController(
            ILocationsService service,
            IMapper mapper,
            IPmApiService pmApiService
        )
            : base(service, mapper)
        {
            _pmApiService = pmApiService;
        }

        [HttpGet("{id:guid}/LogisticsAtStartLocation")]
        public async Task<IActionResult> GetLogisticsAtStartLocation(Guid id)
        {
            var locationResult = await Service.GetByIdAsync(id);
            if (!locationResult.IsSuccess)
                return locationResult.ToActionResult(this, null);

            var logistics = locationResult.Data.LogisticsWithThisStartLocation;
            return Ok(Mapper.Map<IEnumerable<Logistic>, IEnumerable<LogisticGwDto>>(logistics));
        }

        [HttpGet("{id:guid}/LogisticsAtEndLocation")]
        public async Task<IActionResult> GetLogisticsAtEndLocation(Guid id)
        {
            var locationResult = await Service.GetByIdAsync(id);
            if (!locationResult.IsSuccess)
                return locationResult.ToActionResult(this, null);

            var logistics = locationResult.Data.LogisticsWithThisEndLocation;
            return Ok(Mapper.Map<IEnumerable<Logistic>, IEnumerable<LogisticGwDto>>(logistics));
        }

        [HttpGet("{id:guid}/Meetings")]
        public async Task<IActionResult> GetMeetingsByLocationId(Guid id)
        {
            var locationResult = await Service.GetByIdAsync(id);
            if (!locationResult.IsSuccess)
                return locationResult.ToActionResult(this, null);

            var meetingIds =
                locationResult.Data.LocationMeetings.Select(lm => lm.MeetingId)
                ?? Enumerable.Empty<Guid>();
            var endpoint = $"api/meetings/{meetingIds.ToIdsQueryString()}";
            var meetingResults = await _pmApiService.GetAsync<IEnumerable<MeetingGwDto>>(endpoint);
            return meetingResults.ToActionResult(this, x => Ok(x));
        }
    }
}
