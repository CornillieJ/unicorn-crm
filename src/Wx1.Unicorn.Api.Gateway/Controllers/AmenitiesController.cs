using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Gateway.Controllers.Base;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using RouteAttribute = Microsoft.AspNetCore.Mvc.RouteAttribute;

namespace Wx1.Unicorn.Api.Gateway.Controllers
{
    [ApiController]
    [Route("api/amenities")]
    public class AmenitiesController : CrmPassThroughController<AmenityDto>
    {
        public AmenitiesController(ICrmApiService apiService)
            : base(apiService, "api/amenities") { }
    }
}
