using MapsterMapper;
using Wx1.Unicorn.Api.Contracts.Dtos.Gateway;
using Wx1.Unicorn.Api.Gateway.Controllers.Base;
using Wx1.Unicorn.Api.Gateway.Core.Entities;
using Wx1.Unicorn.Api.Gateway.Core.Services.Interfaces;

namespace Wx1.Unicorn.Api.Gateway.Controllers
{
    public class LocationController : CrudController<Location, LocationGwDto, ILocationsService>
    {
        public LocationController(ILocationsService service, IMapper mapper) : base(service, mapper)
        {

        }
    }
}
