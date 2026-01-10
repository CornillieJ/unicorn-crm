using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Api.Pm.Controllers.Base;
using Wx1.Unicorn.Api.Pm.Core.Entities;
using Wx1.Unicorn.Api.Pm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Extensions;

namespace Wx1.Unicorn.Api.Pm.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SessionTypesController
        : CrudController<SessionType, SessionTypeDto, ISessionTypeService>
    {
        private readonly ISessionsService _sessionService;

        public SessionTypesController(ISessionsService sessionService, IMapper mapper)
            : base(sessionService.Types, mapper)
        {
            _sessionService = sessionService;
        }

        [HttpGet("{id:guid}/Sessions")]
        public async Task<IActionResult> GetSessionssWithType(Guid id)
        {
            var result = await _sessionService.GetByTypeIdAsync(id);
            if (!result.IsSuccess)
                return result.ToActionResult(this, null);
            return result.ToActionResult(
                this,
                s => Ok(Mapper.Map<IEnumerable<Session>, IEnumerable<SessionDto>>(s))
            );
        }
    }
}
