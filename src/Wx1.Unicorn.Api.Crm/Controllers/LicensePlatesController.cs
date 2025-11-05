using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Controllers;

public class LicensePlatesController
    : CrudController<LicensePlate, LicensePlateDto, ILicensePlatesService>
{
    private readonly IPeopleService _peopleService;
    private readonly IDepartmentsService _departmentsService;
    private readonly IMapper<Person, PersonDto> _personMapper;
    private readonly IMapper<Department, DepartmentDto> _departmentMapper;
    public LicensePlatesController(
        ILicensePlatesService service,
        IPeopleService peopleService,
        IDepartmentsService departmentsService,
        IMapper<LicensePlate, LicensePlateDto> mapper,
        IMapper<Person, PersonDto> personMapper,
        IMapper<Department, DepartmentDto> departmentMapper
    )
        : base(service, mapper)
    {
        _peopleService = peopleService;
        _departmentsService = departmentsService;
        _personMapper = personMapper;
        _departmentMapper = departmentMapper;
    }

    [HttpGet("{id:guid}/People")]
    public async Task<IActionResult> GetPeopleWithLicensePlate(Guid id)
    {
        var licensePlateResult = await Service.GetByIdAsync(id);
        if (!licensePlateResult.IsSuccess)
            return licensePlateResult.ToActionResult(this, Ok);
        
        var peopleIds = licensePlateResult.Data.People.Select(p => p.Id);
        var peopleResult = await _peopleService.GetByIdsAsync(peopleIds);
        return peopleResult.ToActionResult(this, p=> Ok(_personMapper.ToDto(p)));
    }

    [HttpGet("{id:guid}/Departments")]
    public async Task<IActionResult> GetDepartmentsWithLicensePlate(Guid id)
    {
        var licensePlateResult = await Service.GetByIdAsync(id);
        if (!licensePlateResult.IsSuccess)
            return licensePlateResult.ToActionResult(this, Ok);
        
        var departmentIds = licensePlateResult.Data.Departments.Select(d => d.Id);
        var departmentResult = await _departmentsService.GetByIdsAsync(departmentIds);
        return departmentResult.ToActionResult(this, d => Ok(_departmentMapper.ToDto(d)));
    }
}
