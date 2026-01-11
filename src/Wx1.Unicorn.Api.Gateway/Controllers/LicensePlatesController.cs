using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Gateway.Controllers.Base;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Gateway.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Extensions;

namespace Wx1.Unicorn.Api.Gateway.Controllers
{
    [ApiController]
    [Route("api/licenseplates")]
    public class LicensePlatesController : CrmPassThroughController<LicensePlateDto>
    {
        private readonly ILicensePlatesService _service;

        public LicensePlatesController(
            ICrmApiService apiService,
            ILicensePlatesService licensePlatesService
        )
            : base(apiService, "api/licenseplates")
        {
            _service = licensePlatesService;
        }

        [HttpGet("{id:guid}/People")]
        public async Task<IActionResult> GetAllPeopleWithLicensePlate(Guid id)
        {
            var result = await _service.GetPeopleWithLicensePlateAsync<IEnumerable<PersonDto>>(
                EndpointUrl,
                id
            );
            return result.ToActionResult(this, x => Ok(x));
        }

        [HttpGet("{id:guid}/Departments")]
        public async Task<IActionResult> GetAllDepartmentsWithLicensePlate(Guid id)
        {
            var result = await _service.GetDepartmentsWithLicensePlateAsync<
                IEnumerable<DepartmentDto>
            >(EndpointUrl, id);
            return result.ToActionResult(this, x => Ok(x));
        }
    }
}
