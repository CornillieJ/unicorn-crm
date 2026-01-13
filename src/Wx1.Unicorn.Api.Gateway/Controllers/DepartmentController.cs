using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Gateway.Controllers.Base;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Gateway.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Gateway.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Gateway.Extensions;
using Wx1.Unicorn.Api.Shared.Extensions;

namespace Wx1.Unicorn.Api.Gateway.Controllers
{
    public class DepartmentController : PassThroughController<DepartmentDto>
    {
        private readonly IMeetingService _meetingService;

        public DepartmentController(ICrmApiService crmApiService, IMeetingService meetingService)
            : base(crmApiService, "api/Departments")
        {
            _meetingService = meetingService;
        }

        [HttpGet("{id:guid}/People")]
        public async Task<IActionResult> GetPeopleWithDepartment(Guid id) =>
            await GetSubEndpoint<IEnumerable<PersonDto>>(id, "People");

        [HttpGet("{id:guid}/PointsOfContact")]
        public async Task<IActionResult> GetPointsOfContactWithDepartment(Guid id) =>
            await GetSubEndpoint<IEnumerable<PointOfContactDto>>(id, "PointsOfContact");

        [HttpGet("{id:guid}/LicensePlates")]
        public async Task<IActionResult> GetLicensePlatesWithDepartment(Guid id) =>
            await GetSubEndpoint<IEnumerable<LicensePlateDto>>(id, "LicensePlates");

        [HttpGet("{id:guid}/MeetingsAgain")]
        public async Task<IActionResult> GetMeetingsByDepartment(Guid id)
        {
            var departmentResult = await ApiService.GetAsync<DepartmentDto>(EndpointUrl, id);
            if (!departmentResult.IsSuccess)
                return departmentResult.ToActionResult(this, _ => NoContent());

            var meetingsResult = await _meetingService.GetMeetingsInDepartment(
                (DepartmentRequestModel)departmentResult.Data.ToRequestModel()
            );
            return meetingsResult.ToActionResult(this, x => Ok(x));
        }
    }
}
