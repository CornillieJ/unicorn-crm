using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Api.Gateway.Controllers.Base;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Shared.Extensions;

namespace Wx1.Unicorn.Api.Gateway.Controllers
{
    public class PointsOfContactController : PassThroughController<PointOfContactDto>
    {
        public PointsOfContactController(ICrmApiService crmApiService)
            : base(crmApiService, "api/pointsofcontact") { }

        [HttpGet("by-department/{departmentId:guid}")]
        public async Task<IActionResult> GetAllPOCByDepartment(Guid id, Guid departmentId) =>
            await GetSubEndpoint<IEnumerable<PointOfContactDto>>(
                id,
                $"by-department/{departmentId}"
            );

        [HttpGet("by-departmentids")]
        public async Task<IActionResult> GetAllPOCByDepartmentIds(IEnumerable<Guid> ids) =>
            await GetSubEndpoint<IEnumerable<PointOfContactDto>>(ids, "by-departmentids");
    }
}
