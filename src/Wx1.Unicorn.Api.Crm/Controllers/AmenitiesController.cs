using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Crm.Controllers.Base;
using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Controllers
{
    public class AmenitiesController : CrudController<Amenity, AmenityDto, IAmenitiesService>
    {
        public AmenitiesController(
            IAmenitiesService service,
            IMapper mapper
        )
            : base(service, mapper)
        {
        }
    }
}
