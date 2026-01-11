using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Gateway.Controllers.Base;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Shared.Extensions;

namespace Wx1.Unicorn.Api.Gateway.Controllers
{
    public class ServiceController : PassThroughController<ServiceDto>
    {
        private readonly IServiceService _serviceService;

        public ServiceController(IApiService apiService, IServiceService serviceService)
            : base(apiService, "api/services")
        {
            _serviceService = serviceService;
        }

        [HttpGet("{id:guid}/Amenities")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAmenitiesFromService(Guid id)
        {
            var result = await _serviceService.GetByAmenityId(id);
            return result.ToActionResult(this, a => Ok(a));
        }

        [HttpGet("by-amenities")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetServicesFromAmenities([FromQuery] List<Guid> amenityIds)
        {
            var servicesResults = await _serviceService.GetByAmenityIds(amenityIds);
            return servicesResults.ToActionResult(this, a => Ok(a));
        }
    }
}
