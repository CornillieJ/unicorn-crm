using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Crm.Controllers.Base;
using Wx1.Unicorn.Api.Crm.Core.Services;
using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Controllers
{
    public class HistoryTypesController : CrudController<HistoryType, HistoryTypeDto, IHistoryTypesService>
    {
        private readonly IHistoriesService _historyService;

        public HistoryTypesController(IHistoriesService historiesService, IMapper mapper)
        : base(historiesService.HistoryTypes, mapper)
        {
            
        }
    }
}
