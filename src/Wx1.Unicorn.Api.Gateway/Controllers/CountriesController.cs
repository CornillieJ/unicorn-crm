using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Gateway.Controllers.Base;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Gateway.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Extensions;

namespace Wx1.Unicorn.Api.Gateway.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CountriesController : PassThroughController<CountryDto>
    {
        private readonly ICountriesService _countriesService;

        public CountriesController(ICountriesService countriesService, ICrmApiService crmApiService)
            : base(crmApiService, "api/Countries")
        {
            _countriesService = countriesService;
        }

        [HttpGet("{id:guid}/People")]
        public Task<IActionResult> GetPeopleFromCountry(Guid id) =>
            GetSubEndpoint<IEnumerable<PersonDto>>(id, "People");

        [HttpGet("{id:guid}/Organisations")]
        public Task<IActionResult> GetOrganisationsFromCountry(Guid id) =>
            GetSubEndpoint<IEnumerable<OrganisationDto>>(id, "Organisations");

        [HttpGet("{id:guid}/Services")]
        public Task<IActionResult> GetServicesFromCountry(Guid id) =>
            GetSubEndpoint<IEnumerable<ServiceDto>>(id, "Services");

        [HttpGet("{id:guid}/HostedMeetings")]
        public async Task<IActionResult> GetHostedMeetings(Guid id)
        {
            var result = await _countriesService.GetHostedMeetings(id);
            return result.ToActionResult(this, x => Ok(x));
        }

        [HttpGet("{id:guid}/Projects")]
        public async Task<IActionResult> GetHostedProjects(Guid id)
        {
            var result = await _countriesService.GetProjectsFromCountry(id);
            return result.ToActionResult(this, x => Ok(x));
        }
    }
}
