using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Api.Gateway.Controllers.Base;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Shared.Extensions;

namespace Wx1.Unicorn.Api.Gateway.Controllers
{
    public class ProjectTypesController : PassThroughController<ProjectTypeDto>
    {
        public ProjectTypesController(IPmApiService pmApiService)
            : base(pmApiService, "api/projecttypes")
        {
        }

        [HttpGet("{id:guid}/Projects")]
        public async Task<IActionResult> GetAllProjectsOfType(Guid id) =>
            await GetSubEndpoint<IEnumerable<ProjectDto>>(id, "Projects");
    }
}
