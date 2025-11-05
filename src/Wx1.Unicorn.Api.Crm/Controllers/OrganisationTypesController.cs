using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Controllers
{
    public class OrganisationTypesController
        : CrudController<OrganisationType, OrganisationTypeDto, IOrganisationTypesService>
    {
        private readonly IOrganisationsService _organisationsService;
        private readonly IMapper<Organisation, OrganisationDto> _organisationMapper;

        public OrganisationTypesController(
            IMapper<OrganisationType, OrganisationTypeDto> mapper,
            IOrganisationsService organisationsService,
            IMapper<Organisation, OrganisationDto> organisationMapper
        )
            : base(organisationsService.OrganisationTypes, mapper)
        {
            _organisationsService = organisationsService;
            _organisationMapper = organisationMapper;
        }

        [HttpGet("{Guid:id}/Organisations")]
        public async Task<IActionResult> GetOrganisationsByOrganisationType(string Guid, Guid id)
        {
            var result = await _organisationsService.GetOrganisationsByOrganisationTypeIdAsync(id);
            return result.ToActionResult(this, item => Ok(_organisationMapper.ToDto(item)));
        }
    }
}
