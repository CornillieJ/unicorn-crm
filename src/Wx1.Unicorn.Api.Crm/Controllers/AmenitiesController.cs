using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Crm.Controllers.Base;
using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Controllers
{
    public class AmenitiesController : CrudController<Amenity, AmenityDto, IAmenitiesService>
    {
        private readonly IServicesService _servicesService;

        public AmenitiesController(
            IAmenitiesService service,
            IServicesService servicesService,
            IMapper mapper
        )
            : base(service, mapper)
        {
            _servicesService = servicesService;
        }

        [HttpGet("{id:guid}/Services")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetServices(Guid id)
        {
            var servicesResult = await _servicesService.GetByAmenityId(id);
            return servicesResult.ToActionResult(
                this,
                s => Ok(Mapper.Map<IEnumerable<Service>, IEnumerable<ServiceDto>>(s))
            );
        }
    }
}
