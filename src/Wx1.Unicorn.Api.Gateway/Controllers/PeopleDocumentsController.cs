using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Contracts.Dtos.Gateway;
using Wx1.Unicorn.Api.Gateway.Controllers.Base;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Shared.Extensions;

namespace Wx1.Unicorn.Api.Gateway.Controllers
{
    public class PeopleDocumentsController : PassThroughController<PeopleDocumentDto>
    {
        public PeopleDocumentsController(ICrmApiService crmApiService)
            : base(crmApiService, "api/documents") { }

        [HttpGet("{id:guid}/Download")]
        public async Task<IActionResult> DownloadDocument(Guid id) =>
            await GetSubEndpoint<IEnumerable<PeopleDocumentDto>>(id, "Download");

        [HttpGet("by-types")]
        public async Task<IActionResult> GetAllDocumentsOfTypes(Guid id) =>
            await GetSubEndpoint<IEnumerable<PeopleDocumentDto>>(id, "by-types");

        [HttpGet("{id:guid}/Person")]
        public async Task<IActionResult> GetPersonRelatedToDocument(Guid id) =>
            await GetSubEndpoint<IEnumerable<PersonDto>>(id, "Person");

        [HttpGet("{id:guid}/Type")]
        public async Task<IActionResult> GetTypeOfDocument(Guid id) =>
            await GetSubEndpoint<IEnumerable<PeopleDocumentTypeDto>>(id, "Type");

        [HttpPost("Upload")]
        public async Task<IActionResult> UploadDocument(Guid id) =>
            await GetSubEndpointWithoutId<IEnumerable<PeopleDocumentDto>>("Upload");
    }
}
