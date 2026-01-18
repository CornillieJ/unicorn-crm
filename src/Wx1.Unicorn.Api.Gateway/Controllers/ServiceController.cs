using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Contracts.Dtos.Gateway;
using Wx1.Unicorn.Api.Gateway.Controllers.Base;
using Wx1.Unicorn.Api.Gateway.Core.Entities;
using Wx1.Unicorn.Api.Gateway.Core.Extensions;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Gateway.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Extensions;

namespace Wx1.Unicorn.Api.Gateway.Controllers
{
    public class ServiceController : PassThroughController<ServiceDto>
    {
        private readonly ILogisticService _logisticService;
        private readonly IMapper _mapper;

        public ServiceController(
            ICrmApiService crmApiService,
            ILogisticService logisticService,
            IMapper mapper
        )
            : base(crmApiService, "api/services")
        {
            _logisticService = logisticService;
            _mapper = mapper;
        }

        [HttpGet("{id:guid}/Amenities")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAmenitiesFromService(Guid id) =>
            await GetSubEndpoint<IEnumerable<AmenityDto>>(id, "Amenities");

        [HttpGet("by-amenities")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetServicesFromAmenities([FromQuery] List<Guid> amenityIds)
        {
            if (amenityIds == null || amenityIds.Count == 0)
                return BadRequest("At least one amenityIds value must be provided.");

            var result = await ApiService.GetAsync<IEnumerable<ServiceDto>>(
                $"api/services/by-amenities?{amenityIds.ToIdsQueryString("amenityIds")}"
            );
            return result.ToActionResult(this, x => Ok(x));
        }

        [HttpGet("{id:guid}/Logistics")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetLogisticsFromService(Guid id)
        {
            var result = await _logisticService.GetLogisticsForService(id);
            return result.ToActionResult(
                this,
                x => Ok(_mapper.Map<IEnumerable<Logistic>, IEnumerable<LogisticGwDto>>(x))
            );
        }
    }
}
