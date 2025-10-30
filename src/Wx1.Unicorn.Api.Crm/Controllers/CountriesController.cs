using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;
namespace Wx1.Unicorn.Api.Crm.Controllers;

public class CountriesController : CrudController<Country,CountryDto,ICountriesService>
{
    //Example of how to create a controller. This is only step 1. The Service still needs to de implemented and then added to the DI container
    public CountriesController(ICountriesService service, IMapper<Country, CountryDto> mapper) : base(service, mapper) {}
}