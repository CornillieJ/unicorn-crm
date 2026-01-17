using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Gateway.Controllers.Base;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Gateway.Core.Services.Interfaces;

namespace Wx1.Unicorn.Api.Gateway.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CountriesController : PassThroughController<CountryDto>
    {
        private readonly ICountriesService _countriesService;

        public CountriesController(
            ICountriesService countriesService,
            ICrmApiService crmApiService
        ) : base(crmApiService, "api/Countries")
        {
            _countriesService = countriesService;
        }

    }
}
