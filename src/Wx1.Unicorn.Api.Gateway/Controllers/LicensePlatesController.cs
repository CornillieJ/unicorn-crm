using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Gateway.Controllers.Base;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Shared.Extensions;

namespace Wx1.Unicorn.Api.Gateway.Controllers
{
    public class LicensePlatesController : PassThroughController<LicensePlateDto>
    {
        public LicensePlatesController(ICrmApiService crmApiService)
            : base(crmApiService, "api/licenseplates")
        {
        }

        [HttpGet("{id:guid}/People")]
        public async Task<IActionResult> GetAllPeopleWithLicensePlate(Guid id) =>
            await GetSubEndpoint<IEnumerable<PersonDto>>(id, "People");

        [HttpGet("{id:guid}/Departments")]
        public async Task<IActionResult> GetAllDepartmentsWithLicensePlate(Guid id) =>
            await GetSubEndpoint<IEnumerable<DepartmentDto>>(id, "Departments");
    }
}
