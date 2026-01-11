using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Gateway.Controllers.Base;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Gateway.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Extensions;

namespace Wx1.Unicorn.Api.Gateway.Controllers
{
    [ApiController]
    [Route("localhost:7127/api/documenttypes")]
    public class PeopleDocumentTypesController : PassThroughController<DocumentTypeDto>
    {
        private readonly IPeopleDocumentTypesService _service;
        public PeopleDocumentTypesController(IApiService apiService, IPeopleDocumentTypesService documentTypesService)
            : base(apiService, "api/documenttypes")
        {
            _service = documentTypesService;
        }

        //{id}/Documents endpoint
        [HttpGet("{id:guid}/Documents")]
        public async Task<IActionResult> GetAllDocumentsOfType(Guid id)
        {
            var result = await _service.GetDocumentsOfTypeAsync<IEnumerable<DocumentDto>>(EndpointUrl, id);
            return result.ToActionResult(this, x => Ok(x));
        }
    }
}
