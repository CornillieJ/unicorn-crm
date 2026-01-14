using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Api.Gateway.Controllers.Base;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Shared.Extensions;

namespace Wx1.Unicorn.Api.Gateway.Controllers
{
    public class ProgressStatusesController : PassThroughController<ProgressStatusDto>
    {
        public ProgressStatusesController(IPmApiService pmApiService)
            : base(pmApiService, "api/progressstatuses")
        {
        }

        [HttpGet("{id:guid}/Projects")]
        public async Task<IActionResult> GetAllProjectsByProgressStatus(Guid id) =>
            await GetSubEndpoint<IEnumerable<ProjectDto>>(id, "Projects");
    }
}
