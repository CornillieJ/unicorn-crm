using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Crm.Controllers.Base;
using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Controllers;

public class LicensePlatesController
    : CrudController<LicensePlate, LicensePlateDto, ILicensePlatesService>
{
    private readonly IPeopleService _peopleService;
    private readonly IDepartmentsService _departmentsService;

    public LicensePlatesController(
        ILicensePlatesService service,
        IPeopleService peopleService,
        IDepartmentsService departmentsService,
        IMapper mapper
    )
        : base(service, mapper)
    {
        _peopleService = peopleService;
        _departmentsService = departmentsService;
    }

    [HttpGet("{id:guid}/People")]
    public async Task<IActionResult> GetPeopleWithLicensePlate(Guid id)
    {
        var licensePlateResult = await Service.GetByIdAsync(id);
        if (!licensePlateResult.IsSuccess)
            return licensePlateResult.ToActionResult(this, null);

        var peopleIds = licensePlateResult.Data.People?.Select(p => p.Id) ?? [];
        var peopleResult = await _peopleService.GetByIdsAsync(peopleIds);
        return peopleResult.ToActionResult(
            this,
            p => Ok(Mapper.Map<IEnumerable<Person>, IEnumerable<PersonDto>>(p))
        );
    }

    [HttpGet("{id:guid}/Departments")]
    public async Task<IActionResult> GetDepartmentsWithLicensePlate(Guid id)
    {
        var licensePlateResult = await Service.GetByIdAsync(id);
        if (!licensePlateResult.IsSuccess)
            return licensePlateResult.ToActionResult(this, null);

        var departmentIds = licensePlateResult.Data.Departments.Select(d => d.Id);
        var departmentResult = await _departmentsService.GetByIdsAsync(departmentIds);
        return departmentResult.ToActionResult(
            this,
            d => Ok(Mapper.Map<IEnumerable<Department>, IEnumerable<DepartmentDto>>(d))
        );
    }
}
