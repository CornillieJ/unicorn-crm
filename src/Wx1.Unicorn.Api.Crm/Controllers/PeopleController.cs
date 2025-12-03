using MapsterMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Crm.Controllers.Base;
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
            IPeopleService service, IMapper mapper
, IPositionsService positionsService, IRelationsService relationsService, IDocumentsService documentsService, IInsightsService insightsService, IHistoriesService historiesService, ILicensePlatesService licensePlatesService)
            : base(service, mapper)
        {
            _positionsService = positionsService;
            _relationsService = relationsService;
            _documentsService = documentsService;
            _insightsService = insightsService;
            _historiesService = historiesService;
            _licensePlatesService = licensePlatesService;
        }
    }
}
