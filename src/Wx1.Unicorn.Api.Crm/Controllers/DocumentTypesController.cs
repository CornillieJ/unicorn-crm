using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Crm.Core.Services;
using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;
namespace Wx1.Unicorn.Api.Crm.Controllers;

public class DocumentTypesController : CrudController<DocumentType, DocumentTypeDto, IDocumentTypesService>
{
    private readonly IDocumentsService _documentsService;
    public DocumentTypesController(
        IDocumentsService documentsService,
        IMapper<DocumentType, DocumentTypeDto> mapper) 
        : base(documentsService.Types, mapper)
    {
        _documentsService = documentsService;
    }
    
    [HttpGet("{id:guid}/Documents")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetDocumentsWithType(Guid id)
    {
        var typeResult = await Service.GetByIdAsync(id);
        if (!typeResult.IsSuccess)
            return typeResult.ToActionResult(this, Ok);
        
        var documentIds = typeResult.Data.Documents.Select(d => d.Id).ToList();
        var documentsResult = await _documentsService.GetByIdsAsync(documentIds);
        
        return documentsResult.ToActionResult(this, Ok);
    }
    
}