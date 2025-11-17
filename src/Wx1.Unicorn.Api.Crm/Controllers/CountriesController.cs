using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Controllers
{
    public class CountriesController : CrudController<Country, CountryDto, ICountriesService>
    {
        public CountriesController(
            ICountriesService service,
            IMapper<Country, CountryDto> mapper
        )
            : base(service, mapper)
        {
        }


    }
}
