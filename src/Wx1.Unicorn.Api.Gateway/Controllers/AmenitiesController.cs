using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Gateway.Controllers.Base;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;

namespace Wx1.Unicorn.Api.Gateway.Controllers
{
    public class AmenitiesController : PassThroughController<AmenityDto>
    {
        public AmenitiesController(IApiService apiService)
        : base(apiService, "api/amenities") { }
    }
}
