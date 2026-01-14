using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Gateway.Controllers.Base;
using Wx1.Unicorn.Api.Gateway.Core.Extensions;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Shared.Extensions;

namespace Wx1.Unicorn.Api.Gateway.Controllers
{
    public class ServiceController : PassThroughController<ServiceDto>
    {

        public ServiceController(IPmApiService pmApiService) : base(pmApiService, "api/services")
        {
        }

        [HttpGet("{id:guid}/Amenities")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAmenitiesFromService(Guid id) => await GetSubEndpoint<IEnumerable<AmenityDto>>(id, "Amenities");

        [HttpGet("by-amenities")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetServicesFromAmenities([FromQuery] List<Guid> amenityIds)
        {
            var result = await ApiService.GetAsync<IEnumerable<ServiceDto>>($"api/services/by-amenities?{amenityIds.ToIdsQueryString()}");
            return result.ToActionResult(this, x => Ok(x));
        }
    }
}
