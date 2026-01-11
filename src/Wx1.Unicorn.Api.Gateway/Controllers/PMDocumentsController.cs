using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Api.Gateway.Controllers.Base;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Gateway.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Extensions;

namespace Wx1.Unicorn.Api.Gateway.Controllers
{
    [ApiController]
    [Route("localhost:7259/api/documents")]
    public class PMDocumentsController : PassThroughController<DocumentDto>
    {
        private readonly IPMDocumentsService _service;
        public PMDocumentsController(IApiService apiService, IPMDocumentsService documentsService)
            : base(apiService, "api/documents")
        {
            _service = documentsService;
        }

        //{id}/download endpoint
        [HttpGet("{id:guid}/Download")]
        public async Task<IActionResult> DownloadDocument(Guid id)
        {
            var result = await _service.DownloadDocumentAsync<IEnumerable<DocumentDto>>(EndpointUrl, id);
            return result.ToActionResult(this, x => Ok(x));
        }

        //by-types endpoint
        [HttpGet("by-types")]
        public async Task<IActionResult> GetAllDocumentsOfTypes(IEnumerable<Guid> ids)
        {
            var result = await _service.GetDocumentsByTypesAsync<IEnumerable<DocumentDto>>(EndpointUrl, ids);
            return result.ToActionResult(this, x => Ok(x));
        }

        //{id}/Meeting endpoint
        [HttpGet("{id:guid}/Meeting")]
        public async Task<IActionResult> GetPersonRelatedToDocument(Guid id)
        {
            var result = await _service.GetMeetingRelatedToDocumentAsync<IEnumerable<MeetingDto>>(EndpointUrl, id);
            return result.ToActionResult(this, x => Ok(x));
        }

        //{id}/Type endpoint
        [HttpGet("{id:guid}/Type")]
        public async Task<IActionResult> GetTypeOfDocument(Guid id)
        {
            var result = await _service.GetTypeOfDocumentAsync<IEnumerable<DocumentTypeDto>>(EndpointUrl, id);
            return result.ToActionResult(this, x => Ok(x));
        }
    }
}
