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
    [Route("api/pointsofcontact")]
    public class PointsOfContactController : PassThroughController<PointOfContactDto>
    {
        private readonly IPointsOfContactService _service;
        public PointsOfContactController(IApiService apiService, IPointsOfContactService pocService)
            : base(apiService, "api/pointsofcontact")
        {
            _service = pocService;
        }

        //by-department/{departmentId} endpoint
        [HttpGet("by-department/{departmentId:guid}")]
        public async Task<IActionResult> GetAllPOCByDepartment(Guid id)
        {
            var result = await _service.GetPOCByDepartmentAsync<IEnumerable<PointOfContactDto>>(EndpointUrl, id);
            return result.ToActionResult(this, x => Ok(x));
        }

        //{id}/Projects endpoint
        [HttpGet("{id:guid}/Projects")]
        public async Task<IActionResult> GetAllPOCByDepartmentIds(IEnumerable<Guid> ids)
        {
            var result = await _service.GetPOCByDepartmentsAsync<IEnumerable<PointOfContactDto>>(EndpointUrl, ids);
            return result.ToActionResult(this, x => Ok(x));
        }
    }
}
