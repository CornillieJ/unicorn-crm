using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Gateway.Controllers.Base;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Shared.Extensions;

namespace Wx1.Unicorn.Api.Gateway.Controllers
{
    public class DepartmentController : PassThroughController<DepartmentDto>
    {
        private readonly IDepartmentService _departmentService;

        public DepartmentController(IApiService apiService, IDepartmentService departmentService) : base(apiService, "api/departments", "http://localhost:5043/")
        {
            _departmentService = departmentService;
        }

        [HttpGet("{id:guid}/People")]
        public async Task<IActionResult> GetPeopleWithDepartment(Guid id)
        {
            var result = await _departmentService.GetPeopleWithDepartment(id);
            return result.ToActionResult(
                this,
                people => Ok(people)
            );
        }

        [HttpGet("{id:guid}/PointsOfContact")]
        public async Task<IActionResult> GetPointsOfContactWithDepartment(Guid id)
        {
            var result = await _departmentService.GetPointsOfContactWithDepartment(id);
            return result.ToActionResult(
                this,
                pointsOfContact => Ok(pointsOfContact)
            );
        }

        [HttpGet("{id:guid}/LicensePlates")]
        public async Task<IActionResult> GetLicensePlatesWithDepartment(Guid id)
        {
            var result = await _departmentService.GetLicensePlatesWithDepartment(id);
            return result.ToActionResult(
                this,
                licensePlates => Ok(licensePlates)
            );
        }
    }
}
