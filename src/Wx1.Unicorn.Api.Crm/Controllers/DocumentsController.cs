using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Crm.Extensions;
using Wx1.Unicorn.Api.Crm.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Mappers.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Crm.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DocumentsController : BaseController
{
    private readonly IDocumentsService _service;
    private readonly IPeopleService _peopleService;
    private readonly IFileService _fileService;
    private readonly IMapper _mapper;

    public DocumentsController(
        IPeopleService peopleService,
        IFileService fileService,
        IMapper mapper
    )
    {
        _service = peopleService.Documents;
        _fileService = fileService;
        _peopleService = peopleService;
        _mapper = mapper;
    }

    #region Normal endpoints
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public virtual async Task<IActionResult> GetAll()
    {
        var result = await _service.GetAllAsync();
        return result.ToActionResult(
            this,
            items => Ok(_mapper.Map<IEnumerable<Document>, IEnumerable<DocumentDto>>(items))
        );
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public virtual async Task<IActionResult> GetById(Guid id)
    {
        var result = await _service.GetByIdAsync(id);
        return result.ToActionResult(this, item => Ok(_mapper.Map<Document, DocumentDto>(item)));
    }

    [HttpPut]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public virtual async Task<IActionResult> Update([FromBody] DocumentDto dto)
    {
        var result = await _service.UpdateAsync(dto.ToUpdateRequestModel());
        return result.ToActionResult(
            this,
            updated => Ok(_mapper.Map<Document, DocumentDto>(updated))
        );
    }
    #endregion Normal endpoints

    #region Endpoints with file management
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public virtual async Task<IActionResult> Delete(Guid id)
    {
        //Get doc
        var documentResult = await _service.GetByIdAsync(id);
        if (!documentResult.IsSuccess)
            return documentResult.ToActionResult(this, null);

        //Try to delete from files
        var fileResult = _fileService.DeleteFile(documentResult.Data.DocumentUrl);

        //Delete from DB
        var result = await _service.DeleteAsync(id);
        return result.ToActionResult(this, _ => NoContent());
    }

    [HttpGet("{id:guid}/download")]
    public async Task<IActionResult> DownloadDocument(Guid id)
    {
        //Get the doc info
        var result = await _service.GetByIdAsync(id);
        if (!result.IsSuccess)
            return result.ToActionResult(this, _ => NoContent());

        var document = result.Data;

        //Get the stream
        ResultModel<Stream> streamResult;

        if (_fileService.IsExternalUrl(document.DocumentUrl))
            streamResult = await _fileService.GetStreamFromWebAsync(document.DocumentUrl);
        else
            streamResult = await _fileService.GetReadOnlyStreamAsync(document.DocumentUrl);

        return streamResult.ToActionResult(
            this,
            (stream) => File(stream, document.ContentType, document.Name)
        );
    }

    [HttpPost("Upload")]
    public async Task<IActionResult> UploadDocument([FromForm] DocumentUploadDto dto)
    {
        if (dto.File == null)
            return BadRequest("No file uploaded");
        //Save file and get the data
        var saveResult = await _fileService.SaveFileAndGetRequestModelAsync(
            dto.DocumentDto,
            dto.File.OpenReadStream()
        );
        if (!saveResult.IsSuccess)
            return saveResult.ToActionResult(this, _ => NoContent());

        //Save to db if file saved
        var dbResult = await _service.CreateNewAsync(saveResult.Data);

        if (!dbResult.IsSuccess)
            _fileService.DeleteFile(saveResult.Data.DocumentUrl);

        return dbResult.ToActionResult(
            this,
            created =>
                CreatedAtAction(
                    nameof(GetById),
                    new { id = created.Id },
                    _mapper.Map<Document, DocumentDto>(created)
                )
        );
    }
    #endregion Endpoints with file management

    #region Subendpoints
    [HttpGet("by-types/")]
    public async Task<IActionResult> GetDocumentByTypeIds([FromQuery] Guid[] typeIds)
    {
        var result = await _service.GetByTypeIdsAsync(typeIds);
        return result.ToActionResult(
            this,
            p => Ok(_mapper.Map<IEnumerable<Document>, IEnumerable<DocumentDto>>(p))
        );
    }

    [HttpGet("{id:guid}/person")]
    public async Task<IActionResult> GetPersonByDocument(Guid id)
    {
        var documentResult = await _service.GetByIdAsync(id);
        if (!documentResult.IsSuccess)
            return documentResult.ToActionResult(this, _ => NoContent());

        var personResult = await _peopleService.GetByIdAsync(documentResult.Data.PersonId);
        return personResult.ToActionResult(this, p => Ok(_mapper.Map<Person, PersonDto>(p)));
    }

    [HttpGet("{id:guid}/type")]
    public async Task<IActionResult> GetDocumentType(Guid id)
    {
        var documentResult = await _service.GetByIdAsync(id);
        if (!documentResult.IsSuccess)
            return documentResult.ToActionResult(this, _ => NoContent());

        var typeResult = await _service.Types.GetByIdAsync(documentResult.Data.TypeId);
        return typeResult.ToActionResult(
            this,
            t => Ok(_mapper.Map<DocumentType, DocumentTypeDto>(t))
        );
    }
    #endregion Subendpoints
}
