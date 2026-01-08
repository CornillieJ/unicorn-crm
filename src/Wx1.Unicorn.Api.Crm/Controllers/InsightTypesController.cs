using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Crm.Controllers.Base;
using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Controllers
{
    public class InsightTypesController
        : CrudController<InsightType, InsightTypeDto, IInsightTypesService>
    {
        private readonly IInsightsService _insightService;

        public InsightTypesController(IInsightsService insightService, IMapper mapper)
            : base(insightService.InsightTypes, mapper)
        {
            _insightService = insightService;
        }

        [HttpGet("{id:guid}/Insights")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetInsightsWithType(Guid id)
        {
            var insightTypeResult = await Service.GetByIdAsync(id);
            if (!insightTypeResult.IsSuccess)
                return insightTypeResult.ToActionResult(this, null);

            var insightIds =
                insightTypeResult.Data.Insights?.Select(i => i.Id) ?? Enumerable.Empty<Guid>();

            var insightResult = await _insightService.GetByIdsAsync(insightIds);
            return insightResult.ToActionResult(
                this,
                i => Ok(Mapper.Map<IEnumerable<Insight>, IEnumerable<InsightDto>>(i))
            );
        }
    }
}
