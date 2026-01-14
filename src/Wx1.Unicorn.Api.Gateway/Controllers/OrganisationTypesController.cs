using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Gateway.Controllers.Base;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Shared.Extensions;

namespace Wx1.Unicorn.Api.Gateway.Controllers
{
    public class OrganisationTypesController : PassThroughController<OrganisationTypeDto>
    {
        public OrganisationTypesController(ICrmApiService crmApiService)
            : base(crmApiService, "api/organisationtypes")
        {
        }

        [HttpGet("{id:guid}/Organisations")]
        public async Task<IActionResult> GetAllOrganisationsOfType(Guid id) =>
            await GetSubEndpoint<IEnumerable<OrganisationDto>>(id, "Organisations");
    }
}
