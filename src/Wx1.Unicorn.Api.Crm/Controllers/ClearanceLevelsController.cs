using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Crm.Controllers.Base;
using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Controllers
{
    public class ClearanceLevelsController
        : CrudController<ClearanceLevel, ClearanceLevelDto, IClearanceLevelService>
    {
        private readonly IPeopleService _peopleService;

        public ClearanceLevelsController(
            IClearanceLevelService clearanceLevelService,
            IPeopleService peopleService,
            IMapper mapper
        )
            : base(clearanceLevelService, mapper)
        {
            _peopleService = peopleService;
        }

        [HttpGet("{id:guid}/People")]
        public async Task<IActionResult> GetPeopleWithClearanceLevel(Guid id)
        {
            var clearanceLevelResult = await Service.GetByIdAsync(id);
            if (!clearanceLevelResult.IsSuccess)
                return clearanceLevelResult.ToActionResult(this, Ok);

            var peopleIds =
                clearanceLevelResult.Data.People?.Select(p => p.Id) ?? Enumerable.Empty<Guid>();
            var peopleResult = await _peopleService.GetByIdsAsync(peopleIds);

            return peopleResult.ToActionResult(
                this,
                p => Ok(Mapper.Map<IEnumerable<Person>, IEnumerable<PersonDto>>(p))
            );
        }
    }
}
