using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;
namespace Wx1.Unicorn.Api.Crm.Controllers;

public class LicensePlateController : CrudController<LicensePlate, LicensePlateDto, ILicensePlatesService>
{
    public LicensePlateController(ILicensePlatesService service, IMapper<LicensePlate, LicensePlateDto> mapper) : base(service, mapper) {}
}