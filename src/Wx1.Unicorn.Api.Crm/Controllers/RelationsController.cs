using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Mappers.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RelationsController : CrudController<Relation, RelationDto, IRelationsService>
{
    private readonly IPeopleService _peopleService;
    private readonly IMapper<Person, PersonDto> _personMapper;

    public RelationsController(
        IPeopleService peopleService,
        IMapper<Relation, RelationDto> mapper,
        IMapper<Person, PersonDto> personMapper
    )
        : base(peopleService.Relations, mapper)
    {
        _peopleService = peopleService;
        _personMapper = personMapper;
    }

    [HttpGet("between/{person1Id:guid}/{person2Id:guid}")]
    public async Task<IActionResult> GetRelationBetweenPeople(Guid person1Id, Guid person2Id)
    {
        var result = await Service.GetAllRelationsBetweenPeopleAsync(person1Id, person2Id);

        return result.ToActionResult(this, Ok);
    }
}
