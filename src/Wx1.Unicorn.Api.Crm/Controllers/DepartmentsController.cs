using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Crm.Controllers.Base;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Crm.Mappers;
using Wx1.Unicorn.Api.Shared.Mappers.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Controllers;

public class DepartmentsController : CrudController<Department, DepartmentDto, IDepartmentsService>
{
    private readonly IPeopleService _peopleService;
    private readonly IPointsOfContactService _pointsOfContactService;
    private readonly ILicensePlatesService _licensePlatesService;

    public DepartmentsController(
        IDepartmentsService departmentsService,
        IPeopleService peopleService,
        IPointsOfContactService pointsOfContactService,
        ILicensePlatesService licensePlatesService,
        IMapper mapper
    )
        : base(departmentsService, mapper)
    {
        _peopleService = peopleService;
        _pointsOfContactService = pointsOfContactService;
        _licensePlatesService = licensePlatesService;
    }

    [HttpGet("{id:guid}/People")]
    public async Task<IActionResult> GetPeopleWithDepartment(Guid id)
    {
        var departmentResult = await Service.GetByIdAsync(id);
        if (!departmentResult.IsSuccess)
            return departmentResult.ToActionResult(this, null);

        var peopleIds = departmentResult.Data.People?.Select(p => p.Id).ToList() ?? [];

        var peopleResult = await _peopleService.GetByIdsAsync(peopleIds);

        return peopleResult.ToActionResult(
            this,
            p => Ok(Mapper.Map<IEnumerable<Person>, IEnumerable<PersonDto>>(p))
        );
    }

    [HttpGet("{id:guid}/PointsOfContact")]
    public async Task<IActionResult> GetPointsOfContactWithDepartment(Guid id)
    {
        var departmentResult = await Service.GetByIdAsync(id);
        if (!departmentResult.IsSuccess)
            return departmentResult.ToActionResult(this, null);

        var pointsOfContactIds =
            departmentResult.Data.PointsOfContact?.Select(poc => poc.Id).ToList() ?? [];

        var pointsOfContactResult = await _pointsOfContactService.GetByIdsAsync(pointsOfContactIds);

        return pointsOfContactResult.ToActionResult(
            this,
            poc => Ok(Mapper.Map<IEnumerable<PointOfContact>, IEnumerable<PointOfContactDto>>(poc))
        );
    }

    [HttpGet("{id:guid}/LicensePlates")]
    public async Task<IActionResult> GetLicensePlatesWithDepartment(Guid id)
    {
        var departmentResult = await Service.GetByIdAsync(id);
        if (!departmentResult.IsSuccess)
            return departmentResult.ToActionResult(this, null);

        var licensePlateIds =
            departmentResult.Data.LicensePlates?.Select(lp => lp.Id).ToList() ?? [];

        var licensePlatesResult = await _licensePlatesService.GetByIdsAsync(licensePlateIds);

        return licensePlatesResult.ToActionResult(
            this,
            lp => Ok(Mapper.Map<IEnumerable<LicensePlate>, IEnumerable<LicensePlateDto>>(lp))
        );
    }
}
