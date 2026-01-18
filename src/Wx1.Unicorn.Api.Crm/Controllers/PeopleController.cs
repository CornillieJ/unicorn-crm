using MapsterMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Crm.Controllers.Base;
using Wx1.Unicorn.Api.Crm.Core.Services;
using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PeopleController : CrudController<Person, PersonDto, IPeopleService>
    {
        private readonly IPositionsService _positionsService;
        private readonly IRelationsService _relationsService;
        private readonly IDocumentsService _documentsService;
        private readonly IInsightsService _insightsService;
        private readonly IHistoriesService _historiesService;
        private readonly ILicensePlatesService _licensePlatesService;

        public PeopleController(
            IPeopleService service,
            IMapper mapper,
            IPositionsService positionsService,
            IRelationsService relationsService,
            IDocumentsService documentsService,
            IInsightsService insightsService,
            IHistoriesService historiesService,
            ILicensePlatesService licensePlatesService
        )
            : base(service, mapper)
        {
            _positionsService = positionsService;
            _relationsService = relationsService;
            _documentsService = documentsService;
            _insightsService = insightsService;
            _historiesService = historiesService;
            _licensePlatesService = licensePlatesService;
        }

        [HttpGet("{id:guid}/Positions")]
        public async Task<IActionResult> GetPositionsByPersonId(Guid id)
        {
            var personResult = await Service.GetByIdAsync(id);
            if (!personResult.IsSuccess)
                return personResult.ToActionResult(this, null);

            var positionIds = personResult.Data.Positions?.Select(p => p.Id) ?? [];
            var positionsResult = await _positionsService.GetByIdsAsync(positionIds);
            return positionsResult.ToActionResult(
                this,
                p => Ok(Mapper.Map<IEnumerable<Position>, IEnumerable<PositionDto>>(p))
            );
        }

        [HttpGet("{id:guid}/LicensePlates")]
        public async Task<IActionResult> GetLicensePlatesByPersonId(Guid id)
        {
            var personResult = await Service.GetByIdAsync(id);
            if (!personResult.IsSuccess)
                return personResult.ToActionResult(this, null);

            var licensePlateIds = personResult.Data.LicensePlates?.Select(lp => lp.Id) ?? [];
            var licensePlatesResult = await _licensePlatesService.GetByIdsAsync(licensePlateIds);
            return licensePlatesResult.ToActionResult(
                this,
                lp => Ok(Mapper.Map<IEnumerable<LicensePlate>, IEnumerable<LicensePlateDto>>(lp))
            );
        }

        [HttpGet("{id:guid}/Documents")]
        public async Task<IActionResult> GetDocumentsByPersonId(Guid id)
        {
            var personResult = await Service.GetByIdAsync(id);
            if (!personResult.IsSuccess)
                return personResult.ToActionResult(this, null);

            var documentIds = personResult.Data.Documents?.Select(d => d.Id) ?? [];
            var documentsResult = await _documentsService.GetByIdsAsync(documentIds);
            return documentsResult.ToActionResult(
                this,
                d => Ok(Mapper.Map<IEnumerable<Document>, IEnumerable<DocumentDto>>(d))
            );
        }

        [HttpGet("{id:guid}/Insights")]
        public async Task<IActionResult> GetInsightsByPersonId(Guid id)
        {
            var personResult = await Service.GetByIdAsync(id);
            if (!personResult.IsSuccess)
                return personResult.ToActionResult(this, null);

            var insightIds = personResult.Data.Insights?.Select(i => i.Id) ?? [];
            var insightsResult = await _insightsService.GetByIdsAsync(insightIds);
            return insightsResult.ToActionResult(
                this,
                i => Ok(Mapper.Map<IEnumerable<Insight>, IEnumerable<InsightDto>>(i))
            );
        }

        [HttpGet("{id:guid}/Relations")]
        public async Task<IActionResult> GetRelationsByPersonId(Guid id)
        {
            var personResult = await Service.GetByIdAsync(id);
            if (!personResult.IsSuccess)
                return personResult.ToActionResult(this, null);

            var relationIds = personResult.Data.Relations?.Select(r => r.Id) ?? [];
            var relationsResult = await _relationsService.GetByIdsAsync(relationIds);
            return relationsResult.ToActionResult(
                this,
                r => Ok(Mapper.Map<IEnumerable<Relation>, IEnumerable<RelationDto>>(r))
            );
        }

        [HttpGet("{id:guid}/Histories")]
        public async Task<IActionResult> GetHistoriesByPersonId(Guid id)
        {
            var personResult = await Service.GetByIdAsync(id);
            if (!personResult.IsSuccess)
                return personResult.ToActionResult(this, null);

            var historyIds = personResult.Data.Histories?.Select(h => h.Id) ?? [];
            var historiesResult = await _historiesService.GetByIdsAsync(historyIds);
            return historiesResult.ToActionResult(
                this,
                h => Ok(Mapper.Map<IEnumerable<History>, IEnumerable<HistoryDto>>(h))
            );
        }
    }
}
