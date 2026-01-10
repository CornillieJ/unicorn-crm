using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces
{
    public interface IDepartmentService
    {
        Task<ResultModel<IEnumerable<LicensePlateDto>>> GetLicensePlatesWithDepartment(Guid id);
        Task<ResultModel<IEnumerable<PersonDto>>> GetPeopleWithDepartment(Guid id);
        Task<ResultModel<IEnumerable<PointOfContactDto>>> GetPointsOfContactWithDepartment(Guid id);
    }
}
