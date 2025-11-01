using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Controllers;

public class LicensePlatesController
    : CrudController<LicensePlate, LicensePlateDto, ILicensePlatesService>
{
    public LicensePlatesController(
        ILicensePlatesService service,
        IMapper<LicensePlate, LicensePlateDto> mapper
    )
        : base(service, mapper) { }

    [HttpGet("{id:guid}/People")]
    public async Task<IActionResult> GetPeopleWithLicensePlate(Guid id)
    {
        var licensePlateResult = await Service.GetByIdAsync(id);
        return licensePlateResult.ToActionResult(this, lp => Ok(lp.People));
    }

    [HttpGet("{id:guid}/Departments")]
    public async Task<IActionResult> GetDepartmentsWithLicensePlate(Guid id)
    {
        var licensePlateResult = await Service.GetByIdAsync(id);
        return licensePlateResult.ToActionResult(this, lp => Ok(lp.Departments));
    }
}
