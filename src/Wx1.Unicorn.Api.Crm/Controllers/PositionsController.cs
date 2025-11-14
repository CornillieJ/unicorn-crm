using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Crm.Mappers;
using Wx1.Unicorn.Api.Shared.Mappers.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Controllers;

public class PositionsController : CrudController<Position, PositionDto, IPositionsService>
{
    private readonly IPeopleService _peopleService;
    private readonly IMapper<Person, PersonDto> _peopleMapper;

    public PositionsController(
        IPeopleService peopleService,
        IMapper<Position, PositionDto> mapper,
        IMapper<Person, PersonDto> peopleMapper
    )
        : base(peopleService.Positions, mapper)
    {
        _peopleService = peopleService;
        _peopleMapper = peopleMapper;
    }

    [HttpGet("{id:guid}/People")]
    public async Task<IActionResult> GetPeopleWithPosition(Guid id)
    {
        var positionResult = await Service.GetByIdAsync(id);
        if (!positionResult.IsSuccess)
            return positionResult.ToActionResult(this, Ok);

        var peopleIds = positionResult.Data.People?.Select(p => p.Id).ToList() ?? [];

        var peopleResult = await _peopleService.GetByIdsAsync(peopleIds);

        return peopleResult.ToActionResult(this, p => Ok(_peopleMapper.ToDto(p)));
    }
}
