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
        private readonly ISessionsService _sessionsService;
        private readonly ISessionTypeService _sessionTypeService;

        public SessionTypesController(ISessionsService sessionsService, ISessionTypeService sessionTypeService, IMapper mapper)
            : base(sessionTypeService, mapper)
        {
            _sessionsService = sessionsService;
            _sessionTypeService = sessionTypeService;
        }

        [HttpGet("{id:guid}/Sessions")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetSessionsWithType(Guid id)
        {
            var typeResult = await _sessionTypeService.GetByIdAsync(id);
            if (!typeResult.IsSuccess)
                return typeResult.ToActionResult(this, null);

            var sessionIds = typeResult.Data.Sessions?.Select(s => s.Id) ?? [];

            var result = await _sessionsService.GetByIdsAsync(sessionIds);
            return result.ToActionResult(
                this,
                s => Ok(Mapper.Map<IEnumerable<Session>, IEnumerable<SessionDto>>(s))
            );
        }
    }
}
