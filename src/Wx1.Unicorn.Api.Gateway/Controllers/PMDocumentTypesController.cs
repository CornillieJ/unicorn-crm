using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Contracts.Dtos.Gateway;
using Wx1.Unicorn.Api.Gateway.Controllers.Base;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Shared.Extensions;

namespace Wx1.Unicorn.Api.Gateway.Controllers
{
    public class PMDocumentTypesController : PassThroughController<PMDocumentTypeDto>
    {
        public PMDocumentTypesController(IPmApiService pmApiService)
            : base(pmApiService, "api/documenttypes")
        {
        }

        [HttpGet("{id:guid}/Documents")]
        public async Task<IActionResult> GetAllDocumentsOfType(Guid id) =>
            await GetSubEndpoint<IEnumerable<PMDocumentDto>>(id, "Documents");
    }
}
