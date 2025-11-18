using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Crm.Controllers.Base;
using Wx1.Unicorn.Api.Crm.Core.Services;
using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Controllers
{
    public class HistoryTypesController /*: CrudController<HistoryType, HistoryTypeDto, IHistoryTypesService>*/
    {
        //private readonly IHistoryService _historyService;

        //public HistoryTypesController(IDocumentsService documentsService, IMapper mapper)
        //: base(documentsService.Types, mapper)
        //{
        //    _documentsService = documentsService;
        //}

        //[HttpGet("{id:guid}/Documents")]
        //[ProducesResponseType(StatusCodes.Status200OK)]
        //public async Task<IActionResult> GetDocumentsWithType(Guid id)
        //{
        //    var documentsResult = await _documentsService.GetByTypeIdAsync(id);
        //    return documentsResult.ToActionResult(
        //        this,
        //        d => Ok(Mapper.Map<IEnumerable<Document>, IEnumerable<DocumentDto>>(d))
        //    );
        //}
    }
}
