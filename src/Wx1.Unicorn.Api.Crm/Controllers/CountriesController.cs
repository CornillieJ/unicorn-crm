using MapsterMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Crm.Controllers.Base;
using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Controllers
{
    public class CountriesController : CrudController<Country, CountryDto, ICountriesService>
    {
        private readonly IPeopleService _peopleService;
        private readonly IOrganisationsService _organisationsService;
        private readonly IServicesService _servicesService;

        public CountriesController(
            ICountriesService service,
            IPeopleService peopleService,
            IOrganisationsService organisationsService,
            IServicesService servicesService,
            IMapper mapper
        )
            : base(service, mapper)
        {
            _peopleService = peopleService;
            _organisationsService = organisationsService;
            _servicesService = servicesService;
        }

        [HttpGet("{id:guid}/People")]
        public async Task<IActionResult> GetPeopleFromCountry(Guid id)
        {
            var countryResult = await Service.GetByIdAsync(id);
            if (!countryResult.IsSuccess)
                return countryResult.ToActionResult(this, null);

            var peopleIds = countryResult.Data.People?.Select(p => p.Id) ?? [];
            var peopleResult = await _peopleService.GetByIdsAsync(peopleIds);
            return peopleResult.ToActionResult(
                this,
                p => Ok(Mapper.Map<IEnumerable<Person>, IEnumerable<PersonDto>>(p))
            );
        }

        [HttpGet("{id:guid}/Organisations")]
        public async Task<IActionResult> GetOrganisationsFromCountry(Guid id)
        {
            var countryResult = await Service.GetByIdAsync(id);
            if (!countryResult.IsSuccess)
                return countryResult.ToActionResult(this, null);

            var organisationIds = countryResult.Data.Organisations?.Select(o => o.Id) ?? [];
            var organisationsResult = await _organisationsService.GetByIdsAsync(organisationIds);
            return organisationsResult.ToActionResult(
                this,
                o => Ok(Mapper.Map<IEnumerable<Organisation>, IEnumerable<OrganisationDto>>(o))
            );
        }

        [HttpGet("{id:guid}/Services")]
        public async Task<IActionResult> GetServicesFromCountry(Guid id)
        {
            var countryResult = await Service.GetByIdAsync(id);
            if (!countryResult.IsSuccess)
                return countryResult.ToActionResult(this, null);

            var serviceIds = countryResult.Data.Services?.Select(s => s.Id) ?? [];
            var servicesResult = await _servicesService.GetByIdsAsync(serviceIds);
            return servicesResult.ToActionResult(
                this,
                s => Ok(Mapper.Map<IEnumerable<Service>, IEnumerable<ServiceDto>>(s))
            );
        }
    }
}
