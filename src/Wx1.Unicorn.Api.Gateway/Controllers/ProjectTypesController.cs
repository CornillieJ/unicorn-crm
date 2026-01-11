using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Api.Gateway.Controllers.Base;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Gateway.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Extensions;

namespace Wx1.Unicorn.Api.Gateway.Controllers
{
    [ApiController]
    [Route("api/projecttypes")]
    public class ProjectTypesController : PmPassThroughController<ProjectTypeDto>
    {
        private readonly IProjectTypesService _service;

        public ProjectTypesController(
            IPmApiService apiService,
            IProjectTypesService projecttypesService
        )
            : base(apiService, "api/projecttypes")
        {
            _service = projecttypesService;
        }

        [HttpGet("{id:guid}/Projects")]
        public async Task<IActionResult> GetAllProjectsOfType(Guid id)
        {
            var result = await _service.GetProjectsOfTypeAsync<IEnumerable<ProjectDto>>(
                EndpointUrl,
                id
            );
            return result.ToActionResult(this, x => Ok(x));
        }
    }
}
