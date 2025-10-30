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
}
