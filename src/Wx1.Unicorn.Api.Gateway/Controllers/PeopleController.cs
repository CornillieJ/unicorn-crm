using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Contracts.Dtos.Gateway;
using Wx1.Unicorn.Api.Gateway.Controllers.Base;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Gateway.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Extensions;

namespace Wx1.Unicorn.Api.Gateway.Controllers
{
    public class PeopleController : PassThroughController<PersonGwDto>
    {
        private readonly IPersonService _personService;

        public PeopleController(ICrmApiService crmApiService, IPersonService personService)
            : base(crmApiService, "api/people")
        {
            _personService = personService;
        }

        [HttpGet("{id:guid}/Positions")]
        public async Task<IActionResult> GetPositionsByPersonId(Guid id) =>
            await GetSubEndpoint<IEnumerable<PositionDto>>(id, "Positions");

        [HttpGet("{id:guid}/LicensePlates")]
        public async Task<IActionResult> GetLicencePlatesByPersonId(Guid id) =>
            await GetSubEndpoint<IEnumerable<LicensePlateDto>>(id, "LicensePlates");

        [HttpGet("{id:guid}/Documents")]
        public async Task<IActionResult> GetDocumentsByPersonId(Guid id) =>
            await GetSubEndpoint<IEnumerable<DocumentDto>>(id, "Documents");

        [HttpGet("{id:guid}/Insights")]
        public async Task<IActionResult> GetInsightsByPersonId(Guid id) =>
            await GetSubEndpoint<IEnumerable<InsightDto>>(id, "Insights");

        [HttpGet("{id:guid}/Relations")]
        public async Task<IActionResult> GetRelationsByPersonId(Guid id) =>
            await GetSubEndpoint<IEnumerable<RelationDto>>(id, "Relations");

        [HttpGet("{id:guid}/Histories")]
        public async Task<IActionResult> GetHistoriesByPersonId(Guid id) =>
            await GetSubEndpoint<IEnumerable<HistoryDto>>(id, "Histories");

        [HttpGet("{id:guid}/Projects")]
        public async Task<IActionResult> GetProjectsByPersonId(Guid id)
        {
            var result = await _personService.GetProjectsByPersonId(id);
            return result.ToActionResult(this, x => Ok(x));
        }

        [HttpGet("{id:guid}/Meetings")]
        public async Task<IActionResult> GetMeetingsByPersonId(Guid id)
        {
            var result = await _personService.GetMeetingsByPersonId(id);
            return result.ToActionResult(this, x => Ok(x));
        }

        [HttpGet("{id:guid}/Events")]
        public async Task<IActionResult> GetEventsByPersonId(Guid id)
        {
            var result = await _personService.GetEventsByPersonId(id);
            return result.ToActionResult(this, x => Ok(x));
        }
    }
}
