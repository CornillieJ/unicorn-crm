using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Gateway;
using Wx1.Unicorn.Api.Gateway.Controllers.Base;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Gateway.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Extensions;

namespace Wx1.Unicorn.Api.Gateway.Controllers
{
    [ApiController]
    [Route("crm/api/documenttypes")]
    public class PeopleDocumentTypesController : CrmPassThroughController<PeopleDocumentTypeDto>
    {
        private readonly IPeopleDocumentTypesService _service;

        public PeopleDocumentTypesController(
            ICrmApiService apiService,
            IPeopleDocumentTypesService documentTypesService
        )
            : base(apiService, "api/documenttypes")
        {
            _service = documentTypesService;
        }

        [HttpGet("{id:guid}/Documents")]
        public async Task<IActionResult> GetAllDocumentsOfType(Guid id)
        {
            var result = await _service.GetDocumentsOfTypeAsync<IEnumerable<PeopleDocumentDto>>(
                EndpointUrl,
                id
            );
            return result.ToActionResult(this, x => Ok(x));
        }
    }
}
