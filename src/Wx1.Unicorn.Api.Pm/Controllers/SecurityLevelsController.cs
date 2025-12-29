using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Api.Pm.Controllers.Base;
using Wx1.Unicorn.Api.Pm.Core.Entities;
using Wx1.Unicorn.Api.Pm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Extensions;

namespace Wx1.Unicorn.Api.Pm.Controllers;

public class SecurityLevelsController
    : CrudController<SecurityLevel, SecurityLevelDto, ISecurityLevelsService>
{
    private readonly IMeetingsService _meetingsService;

    public SecurityLevelsController(
        IMeetingsService meetingsService,
        ISecurityLevelsService securityLevelsService,
        IMapper mapper
    )
        : base(securityLevelsService, mapper)
    {
        _meetingsService = meetingsService;
    }

    [HttpGet("{id:guid}/Meetings")]
    public async Task<IActionResult> GetMeetingsWithSecurityLevel(Guid id)
    {
        var result = await _meetingsService.GetBySecurityLevelIdAsync(id);
        return result.ToActionResult(
            this,
            m => Ok(Mapper.Map<IEnumerable<Meeting>, IEnumerable<MeetingDto>>(m))
        );
    }
}
