using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Crm.Controllers.Base;
using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Mappers.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RelationsController : CrudController<Relation, RelationDto, IRelationsService>
{
    private readonly IPeopleService _peopleService;

    public RelationsController(IPeopleService peopleService, IMapper mapper)
        : base(peopleService.Relations, mapper)
    {
        _peopleService = peopleService;
    }

    [HttpGet("between/{person1Id:guid}/{person2Id:guid}")]
    public async Task<IActionResult> GetRelationsBetweenPeople(Guid person1Id, Guid person2Id)
    {
        var result = await Service.GetAllRelationsBetweenPeopleAsync(person1Id, person2Id);

        return result.ToActionResult(
            this,
            relations => Ok(Mapper.Map<IEnumerable<Relation>, IEnumerable<RelationDto>>(relations))
        );
    }
}
