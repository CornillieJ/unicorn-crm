using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Gateway.Controllers.Base;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Gateway.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Extensions;

namespace Wx1.Unicorn.Api.Gateway.Controllers
{
    [ApiController]
    [Route("api/organisationtypes")]
    public class OrganisationTypesController : CrmPassThroughController<OrganisationTypeDto>
    {
        private readonly IOrganisationTypesService _service;

        public OrganisationTypesController(
            ICrmApiService apiService,
            IOrganisationTypesService organisationtypesService
        )
            : base(apiService, "api/organisationtypes")
        {
            _service = organisationtypesService;
        }

        [HttpGet("{id:guid}/Organisations")]
        public async Task<IActionResult> GetAllOrganisationsOfType(Guid id)
        {
            var result = await _service.GetOrganisationsOfTypeAsync<IEnumerable<OrganisationDto>>(
                EndpointUrl,
                id
            );
            return result.ToActionResult(this, x => Ok(x));
        }
    }
}
