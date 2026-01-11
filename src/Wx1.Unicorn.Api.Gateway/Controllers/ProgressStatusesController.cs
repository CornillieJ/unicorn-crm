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
    [Route("api/progressstatuses")]
    public class ProgressStatusesController : PassThroughController<ProgressStatusDto>
    {
        private readonly IProgressStatusesService _service;
        public ProgressStatusesController(IApiService apiService, IProgressStatusesService progressStatusService)
            : base(apiService, "api/progressstatuses")
        {
            _service = progressStatusService;
        }

        //{id}/Projects endpoint
        [HttpGet("{id:guid}/Projects")]
        public async Task<IActionResult> GetAllProjectsByProgressStatus(Guid id)
        {
            var result = await _service.GetProjectsByProgressStatusAsync<IEnumerable<ProjectDto>>(EndpointUrl, id);
            return result.ToActionResult(this, x => Ok(x));
        }
    }
}
