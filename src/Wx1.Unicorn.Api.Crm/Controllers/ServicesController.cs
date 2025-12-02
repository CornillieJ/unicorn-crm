using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Crm.Controllers.Base;
using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Controllers
{
    public class ServicesController : CrudController<Service, ServiceDto, IServicesService>
    {
        private readonly IAmenitiesService _amenitiesService;
        private readonly ICountriesService _countriesService;

        public ServicesController(
            IServicesService service,
            IMapper mapper,
            IAmenitiesService amenitiesService,
            ICountriesService countriesService
        )
            : base(service, mapper)
        {
            _amenitiesService = amenitiesService;
            _countriesService = countriesService;
        }

        [HttpGet("{id:guid}/Amenities")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAmenitiesFromService(Guid id)
        {
            var serviceResult = await Service.GetByIdAsync(id);
            if (!serviceResult.IsSuccess)
                return serviceResult.ToActionResult(this, Ok);

            var amenitiesIds = serviceResult.Data.Amenities.Select(a => a.Id);
            var amenitiesResults = await _amenitiesService.GetByIdsAsync(amenitiesIds);
            return amenitiesResults.ToActionResult(
                this,
                a => Ok(Mapper.Map<IEnumerable<Amenity>, IEnumerable<AmenityDto>>(a))
            );
        }

        [HttpGet("ByAmenities")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetServicesFromAmenities([FromQuery] List<Guid> amenityIds)
        {
            var allservicesResult = await Service.GetAllAsync();
            if (!allservicesResult.IsSuccess)
                return allservicesResult.ToActionResult(this, Ok);

            var serviceIds = allservicesResult
                .Data.Where(s => amenityIds.All(id => s.Amenities.Any(a => a.Id == id)))
                .Select(s => s.Id)
                .ToList();
            var servicesResults = await Service.GetByIdsAsync(serviceIds);

            return servicesResults.ToActionResult(
                this,
                s => Ok(Mapper.Map<IEnumerable<Service>, IEnumerable<ServiceDto>>(s))
            );
        }
    }
}
