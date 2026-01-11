using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Gateway;
using Wx1.Unicorn.Api.Gateway.Controllers.Base;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Gateway.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Extensions;

namespace Wx1.Unicorn.Api.Gateway.Controllers
{
    [ApiController]
    [Route("pm/api/documenttypes")]
    public class PMDocumentTypesController : PmPassThroughController<PMDocumentTypeDto>
    {
        private readonly IPMDocumentTypesService _service;

        public PMDocumentTypesController(
            IPmApiService apiService,
            IPMDocumentTypesService documenttypesService
        )
            : base(apiService, "api/documenttypes")
        {
            _service = documenttypesService;
        }

        [HttpGet("{id:guid}/Documents")]
        public async Task<IActionResult> GetAllDocumentsOfType(Guid id)
        {
            var result = await _service.GetDocumentsOfTypeAsync<IEnumerable<PMDocumentDto>>(
                EndpointUrl,
                id
            );
            return result.ToActionResult(this, x => Ok(x));
        }
    }
}
