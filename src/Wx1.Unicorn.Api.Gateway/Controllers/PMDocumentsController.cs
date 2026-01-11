using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Gateway;
using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Api.Gateway.Controllers.Base;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Gateway.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Extensions;

namespace Wx1.Unicorn.Api.Gateway.Controllers
{
    [ApiController]
    [Route("pm/api/documents")]
    public class PMDocumentsController : PmPassThroughController<PMDocumentDto>
    {
        private readonly IPMDocumentsService _service;

        public PMDocumentsController(IPmApiService apiService, IPMDocumentsService documentsService)
            : base(apiService, "api/documents")
        {
            _service = documentsService;
        }

        [HttpGet("{id:guid}/Download")]
        public async Task<IActionResult> DownloadDocument(Guid id)
        {
            var result = await _service.DownloadDocumentAsync<IEnumerable<PMDocumentDto>>(
                EndpointUrl,
                id
            );
            return result.ToActionResult(this, x => Ok(x));
        }

        [HttpGet("by-types")]
        public async Task<IActionResult> GetAllDocumentsOfTypes(IEnumerable<Guid> ids)
        {
            var result = await _service.GetDocumentsByTypesAsync<IEnumerable<PMDocumentDto>>(
                EndpointUrl,
                ids
            );
            return result.ToActionResult(this, x => Ok(x));
        }

        [HttpGet("{id:guid}/Meeting")]
        public async Task<IActionResult> GetMeetingRelatedToDocument(Guid id)
        {
            var result = await _service.GetMeetingRelatedToDocumentAsync<IEnumerable<MeetingDto>>(
                EndpointUrl,
                id
            );
            return result.ToActionResult(this, x => Ok(x));
        }

        [HttpGet("{id:guid}/Type")]
        public async Task<IActionResult> GetProjectRelatedToDocument(Guid id)
        {
            var result = await _service.GetProjectRelatedToDocumentAsync<IEnumerable<ProjectDto>>(
                EndpointUrl,
                id
            );
            return result.ToActionResult(this, x => Ok(x));
        }
    }
}
