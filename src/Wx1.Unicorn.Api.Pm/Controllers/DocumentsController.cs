using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Api.Pm.Core.Entities;
using Wx1.Unicorn.Api.Pm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Pm.Extensions;
using Wx1.Unicorn.Api.Pm.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Controllers.Base;
using Wx1.Unicorn.Api.Shared.Extensions;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Pm.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DocumentsController : BaseController
    {
        private readonly IDocumentsService _service;
        private readonly IMapper _mapper;
        private readonly IFileService _fileService;
        private readonly IMeetingsService _meetingsService;
        private readonly IProjectsService _projectsService;

        public DocumentsController(
            IDocumentsService service,
            IMapper mapper,
            IFileService fileService,
            IMeetingsService meetingsService,
            IProjectsService projectsService
        )
        {
            _service = service;
            _mapper = mapper;
            _fileService = fileService;
            _meetingsService = meetingsService;
            _projectsService = projectsService;
        }

        #region Normal endpoints
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public virtual async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();
            return result.ToActionResult(
                this,
                d => Ok(_mapper.Map<IEnumerable<Document>, IEnumerable<DocumentDto>>(d))
            );
        }

        [HttpGet("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public virtual async Task<IActionResult> GetById(Guid id)
        {
            var result = await _service.GetByIdAsync(id);
            return result.ToActionResult(this, d => Ok(_mapper.Map<Document, DocumentDto>(d)));
        }

        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public virtual async Task<IActionResult> Update([FromBody] DocumentDto dto)
        {
            var result = await _service.UpdateAsync(dto.ToUpdateRequestModel());
            return result.ToActionResult(this, d => Ok(_mapper.Map<Document, DocumentDto>(d)));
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
            if (!fileResult.IsSuccess)
                return fileResult.ToActionResult(this, _ => NoContent());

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
            //Save file and get the data
            var saveResult = await _fileService.SaveFileAndGetRequestModelAsync(
                dto.DocumentDto,
                dto.File.OpenReadStream()
            );
            if (!saveResult.IsSuccess)
                return saveResult.ToActionResult(this, _ => NoContent());

            //Save to db if file saved
            var dbResult = await _service.CreateNewAsync(saveResult.Data);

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

        [HttpGet("{id:guid}/meetings")]
        public async Task<IActionResult> GetMeetingByDocument(Guid id)
        {
            var documentResult = await _service.GetByIdAsync(id);
            if (!documentResult.IsSuccess)
                return documentResult.ToActionResult(this, _ => NoContent());

            var meetingIds = documentResult.Data.Meetings.Select(m => m.Id);
            var meetingResult = await _meetingsService.GetByIdsAsync(meetingIds);
            return meetingResult.ToActionResult(
                this,
                m => Ok(_mapper.Map<IEnumerable<Meeting>, IEnumerable<MeetingDto>>(m))
            );
        }

        [HttpGet("{id:guid}/projects")]
        public async Task<IActionResult> GetProjectByDocument(Guid id)
        {
            var documentResult = await _service.GetByIdAsync(id);
            if (!documentResult.IsSuccess)
                return documentResult.ToActionResult(this, _ => NoContent());

            var projectIds = documentResult.Data.Projects.Select(p => p.Id);
            var ProjectResult = await _projectsService.GetByIdsAsync(projectIds);
            return ProjectResult.ToActionResult(
                this,
                p => Ok(_mapper.Map<IEnumerable<Project>, IEnumerable<ProjectDto>>(p))
            );
        }
        #endregion Subendpoints
    }
}
