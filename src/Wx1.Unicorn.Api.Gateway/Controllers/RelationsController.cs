using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Gateway;
using Wx1.Unicorn.Api.Gateway.Controllers.Base;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Gateway.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Extensions;

namespace Wx1.Unicorn.Api.Gateway.Controllers
{
    public class RelationsController : PassThroughController<RelationGwDto>
    {
        private readonly IEncounterService _encounterService;

        public RelationsController(ICrmApiService crmApiService, IEncounterService encounterService)
            : base(crmApiService, "api/relations")
        {
            _encounterService = encounterService;
        }

        [HttpGet("between/{person1Id:guid}/{person2Id:guid}")]
        public async Task<IActionResult> GetRelationsBetweenTwoPeople(
            Guid person1Id,
            Guid person2Id
        )
        {
            var result = await ApiService.GetAsync<IEnumerable<RelationGwDto>>(
                $"{EndpointUrl}/between/{person1Id}/{person2Id}"
            );
            return result.ToActionResult(this, x => Ok(x));
        }

        [HttpGet("{relationId:guid}/encounters")]
        public async Task<IActionResult> GetEncountersByRelation(Guid relationId)
        {
            var result = await _encounterService.GetByRelationId(relationId);
            return result.ToActionResult(this, x => Ok(x));
        }
    }
}
