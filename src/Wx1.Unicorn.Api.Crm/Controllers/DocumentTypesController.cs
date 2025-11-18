using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Crm.Core.Services;
using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Controllers;

public class DocumentTypesController
    : CrudController<DocumentType, DocumentTypeDto, IDocumentTypesService>
{
    private readonly IDocumentsService _documentsService;
    private readonly IMapper<Document, DocumentDto> _documentMapper;

    public DocumentTypesController(
        IDocumentsService documentsService,
        IMapper<DocumentType, DocumentTypeDto> mapper,
        IMapper<Document, DocumentDto> documentMapper
    )
        : base(documentsService.Types, mapper)
    {
        _documentsService = documentsService;
        _documentMapper = documentMapper;
    }

    [HttpGet("{id:guid}/Documents")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetDocumentsWithType(Guid id)
    {
        var documentsResult = await _documentsService.GetByTypeIdAsync(id);
        return documentsResult.ToActionResult(this, d => Ok(d.Select(_documentMapper.ToDto)));
    }
}
