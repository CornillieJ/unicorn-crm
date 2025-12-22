using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Api.Pm.Controllers.Base;
using Wx1.Unicorn.Api.Pm.Core.Entities;
using Wx1.Unicorn.Api.Pm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Extensions;

namespace Wx1.Unicorn.Api.Pm.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DocumentTypesController
        : CrudController<DocumentType, DocumentTypeDto, IDocumentTypesService>
    {
        private readonly IDocumentsService _documentsService;

        public DocumentTypesController(IDocumentsService documentsService, IMapper mapper)
            : base(documentsService.Types, mapper)
        {
            _documentsService = documentsService;
        }

        [HttpGet("{id:guid}/Documents")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetDocumentsWithType(Guid id)
        {
            var typeResult = await _documentsService.Types.GetByIdAsync(id);
            if (!typeResult.IsSuccess)
                return typeResult.ToActionResult(this, null);

            var documentIds = typeResult.Data.Documents?.Select(d => d.Id) ?? [];

            var result = await _documentsService.GetByIdsAsync(documentIds);
            return result.ToActionResult(
                this,
                d => Ok(Mapper.Map<IEnumerable<Document>, IEnumerable<DocumentDto>>(d))
            );
        }
    }
}
