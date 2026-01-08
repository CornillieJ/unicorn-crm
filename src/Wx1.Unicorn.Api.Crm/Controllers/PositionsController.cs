using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Crm.Controllers.Base;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Crm.Mappers;
using Wx1.Unicorn.Api.Shared.Mappers.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Controllers;

public class PositionsController : CrudController<Position, PositionDto, IPositionsService>
{
    private readonly IPeopleService _peopleService;

    public PositionsController(IPeopleService peopleService, IMapper mapper)
        : base(peopleService.Positions, mapper)
    {
        _peopleService = peopleService;
    }

    [HttpGet("{id:guid}/People")]
    public async Task<IActionResult> GetPeopleWithPosition(Guid id)
    {
        var positionResult = await Service.GetByIdAsync(id);
        if (!positionResult.IsSuccess)
            return positionResult.ToActionResult(this, null);

        var peopleIds = positionResult.Data.People?.Select(p => p.Id).ToList() ?? [];

        var peopleResult = await _peopleService.GetByIdsAsync(peopleIds);

        return peopleResult.ToActionResult(
            this,
            p => Ok(Mapper.Map<IEnumerable<Person>, IEnumerable<PersonDto>>(p))
        );
    }
}
