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
<<<<<<< HEAD
            : base(historiesService.HistoryTypes, mapper) 
        { 
=======
            : base(historiesService.HistoryTypes, mapper)
        {
>>>>>>> d96e4e1b5d3a12577e673ff5015dec7df37d4739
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
