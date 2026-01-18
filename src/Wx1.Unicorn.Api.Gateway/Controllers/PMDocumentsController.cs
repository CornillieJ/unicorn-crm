using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Contracts.Dtos.Gateway;
using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Api.Gateway.Controllers.Base;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Shared.Extensions;

namespace Wx1.Unicorn.Api.Gateway.Controllers
{
    public class PMDocumentsController : PassThroughController<PMDocumentDto>
    {
        public PMDocumentsController(IPmApiService pmApiService)
            : base(pmApiService, "api/documents") { }

        [HttpGet("{id:guid}/Download")]
        public async Task<IActionResult> DownloadDocument(Guid id) =>
            await GetSubEndpoint<IEnumerable<PMDocumentDto>>(id, "Download");

        [HttpGet("by-types")]
        public async Task<IActionResult> GetAllDocumentsOfTypes(Guid id) =>
            await GetSubEndpoint<IEnumerable<PMDocumentDto>>(id, "by-types");

        [HttpGet("{id:guid}/Meeting")]
        public async Task<IActionResult> GetMeetingRelatedToDocument(Guid id) =>
            await GetSubEndpoint<IEnumerable<MeetingDto>>(id, "Meeting");

        [HttpGet("{id:guid}/Type")]
        public async Task<IActionResult> GetProjectRelatedToDocument(Guid id) =>
            await GetSubEndpoint<IEnumerable<ProjectDto>>(id, "Type");

        [HttpPost("Upload")]
        public async Task<IActionResult> UploadDocument(Guid id) =>
            await GetSubEndpointWithoutId<IEnumerable<PMDocumentDto>>("Upload");
    }
}
