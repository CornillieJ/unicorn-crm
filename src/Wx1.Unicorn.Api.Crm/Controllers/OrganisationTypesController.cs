using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Crm.Controllers.Base;
using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Controllers
{
    public class OrganisationTypesController
        : CrudController<OrganisationType, OrganisationTypeDto, IOrganisationTypesService>
    {
        private readonly IOrganisationsService _organisationsService;

        public OrganisationTypesController(
            IOrganisationsService organisationsService,
            IMapper mapper
        )
            : base(organisationsService.Types, mapper)
        {
            _organisationsService = organisationsService;
        }

        [HttpGet("{Guid:id}/Organisations")]
        public async Task<IActionResult> GetOrganisationsWithType(string Guid, Guid id)
        {
            var result = await _organisationsService.GetOrganisationsByOrganisationTypeIdAsync(id);
            return result.ToActionResult(
                this,
                item =>
                    Ok(Mapper.Map<IEnumerable<Organisation>, IEnumerable<OrganisationDto>>(item))
            );
        }
    }
}
