using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Crm.Controllers.Base;
using Wx1.Unicorn.Api.Crm.Core.Services;
using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Controllers
{
    public class HistoryTypesController
        : CrudController<HistoryType, HistoryTypeDto, IHistoryTypesService>
    {
        private readonly IHistoriesService _historyService;

        public HistoryTypesController(IHistoriesService historiesService, IMapper mapper)
            : base(historiesService.HistoryTypes, mapper) 
        { 
            _historyService = historiesService;
        }

        [HttpGet("{id:guid}/Histories")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetHistoriesWithType(Guid id)
        {
            var historiesResult = await _historyService.GetByTypeIdAsync(id);
            return historiesResult.ToActionResult(
                this,
                h => Ok(Mapper.Map<IEnumerable<History>, IEnumerable<HistoryDto>>(h))
            );
        }
    }
}
