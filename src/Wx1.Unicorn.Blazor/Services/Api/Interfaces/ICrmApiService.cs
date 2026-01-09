using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Blazor.Services.Api.Interfaces;

public interface ICrmApiService
{
    Task<ResultModel<List<CountryDto>>> GetCountriesAsync();
    Task<ResultModel<List<OrganisationDto>>> GetOrganisationsByCountryAsync(Guid countryId);
    Task<ResultModel<List<OrganisationDto>>> GetAllOrganisationsAsync();
    Task<ResultModel<List<DepartmentDto>>> GetAllDepartmentsAsync();
    Task<ResultModel<DepartmentDto>> GetDepartmentAsync(Guid departmentId);
    Task<ResultModel<List<DepartmentDto>>> GetDepartmentsByOrganisationAsync(Guid organisationId);
    Task<ResultModel<List<PersonDto>>> GetPeopleByDepartmentAsync(Guid departmentId);
    Task<ResultModel<List<PersonDto>>> GetAllPeopleAsync();
    Task<ResultModel<PersonDto>> GetPersonAsync(Guid personId);
    Task<ResultModel<bool>> DeleteDocumentAsync(Guid documentId);
}
