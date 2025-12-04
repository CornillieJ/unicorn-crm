using MapsterMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Crm.Controllers.Base;
using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InsightsController : CrudController<Insight, InsightDto, IInsightsService>
    {
        private readonly IInsightTypesService _insightTypesService ;
        public InsightsController(
            IInsightsService service,
            IMapper mapper,
            IInsightTypesService insightTypesService
        ) 
            : base(service, mapper)
        {
            _insightTypesService = insightTypesService;
        }
    }
}
