using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Gateway.Controllers.Base;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Gateway.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Extensions;

namespace Wx1.Unicorn.Api.Gateway.Controllers
{
    [ApiController]
    [Route("localhost:7127/api/documents")]
    public class PeopleDocumentsController : PassThroughController<DocumentDto>
    {
        private readonly IPeopleDocumentsService _service;
        public PeopleDocumentsController(IApiService apiService, IPeopleDocumentsService documentsService)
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

        //{id}/Person endpoint
        [HttpGet("{id:guid}/Person")]
        public async Task<IActionResult> GetPersonRelatedToDocument(Guid id)
        {
            var result = await _service.GetPersonRelatedToDocumentAsync<IEnumerable<PersonDto>>(EndpointUrl, id);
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
