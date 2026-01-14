using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Api.Pm.Controllers.Base;
using Wx1.Unicorn.Api.Pm.Core.Entities;
using Wx1.Unicorn.Api.Pm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Extensions;

namespace Wx1.Unicorn.Api.Pm.Controllers;

public class RequestStatusesController
    : CrudController<RequestStatus, RequestStatusDto, IRequestStatusService>
{
    private readonly ISessionsService _sessionsService;

    public RequestStatusesController(
        IRequestStatusService requestStatusService,
        ISessionsService sessionsService,
        IMapper mapper
    )
        : base(requestStatusService, mapper)
    {
        _sessionsService = sessionsService;
    }

    [HttpGet("{id:guid}/Sessions")]
    public async Task<IActionResult> GetSessionsWithStatus(Guid id)
    {
        var statusResult = await Service.GetByIdAsync(id);
        if (!statusResult.IsSuccess)
            return statusResult.ToActionResult(this, null);

        var sessionIds = statusResult.Data.Projects?.Select(s => s.Id) ?? [];
        var result = await _sessionsService.GetByIdsAsync(sessionIds);

        return result.ToActionResult(
            this,
            s => Ok(Mapper.Map<IEnumerable<Session>, IEnumerable<SessionDto>>(s))
        );
    }
}
