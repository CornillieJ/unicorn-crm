using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Crm.Controllers.Base;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Crm.Mappers;
using Wx1.Unicorn.Api.Shared.Mappers.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Controllers;

public class OrganisationsController
    : CrudController<Organisation, OrganisationDto, IOrganisationsService>
{
    private readonly IDepartmentsService _departmentsService;
    private readonly IPeopleService _peopleService;

    public OrganisationsController(
        IOrganisationsService organisationsService,
        IDepartmentsService departmentsService,
        IPeopleService peopleService,
        IMapper mapper
    )
        : base(organisationsService, mapper)
    {
        _departmentsService = departmentsService;
        _peopleService = peopleService;
    }

    [HttpGet("{id:guid}/Departments")]
    public async Task<IActionResult> GetDepartmentsWithOrganisation(Guid id)
    {
        var organisationResult = await Service.GetByIdAsync(id);
        if (!organisationResult.IsSuccess)
            return organisationResult.ToActionResult(this, null);

        var departmentIds = organisationResult.Data.Departments?.Select(d => d.Id).ToList() ?? [];

        var departmentResult = await _departmentsService.GetByIdsAsync(departmentIds);

        return departmentResult.ToActionResult(
            this,
            d => Ok(Mapper.Map<IEnumerable<Department>, IEnumerable<DepartmentDto>>(d))
        );
    }

    [HttpGet("{id:guid}/People")]
    public async Task<IActionResult> GetPeopleWithOrganisation(Guid id)
    {
        var organisationResult = await Service.GetByIdAsync(id);
        if (!organisationResult.IsSuccess)
            return organisationResult.ToActionResult(this, null);

        var peopleIds =
            organisationResult
                .Data.Departments?.SelectMany(d => d.People?.Select(p => p.Id) ?? [])
                .ToList() ?? [];

        var peopleResult = await _peopleService.GetByIdsAsync(peopleIds);

        return peopleResult.ToActionResult(
            this,
            p => Ok(Mapper.Map<IEnumerable<Person>, IEnumerable<PersonDto>>(p))
        );
    }
}
