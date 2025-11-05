using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Controllers
{
    public class OrganisationTypesController : CrudController<OrganisationType, OrganisationTypeDto, IOrganisationTypesService>
    {
        public OrganisationTypesController(
            IOrganisationTypesService service,
            IMapper<OrganisationType,
            OrganisationTypeDto> mapper)
            : base(service, mapper) { }
    }
}
