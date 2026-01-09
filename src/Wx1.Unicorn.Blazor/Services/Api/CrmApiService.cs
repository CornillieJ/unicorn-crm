using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;
using Wx1.Unicorn.Blazor.Services.Api.Interfaces;

namespace Wx1.Unicorn.Blazor.Services.Api;

public class CrmApiService : ICrmApiService
{
    private readonly IApiService _apiService;

    public CrmApiService(IApiService apiService)
    {
        _apiService = apiService;
    }

    public async Task<ResultModel<List<CountryDto>>> GetCountriesAsync()
    {
        return await _apiService.GetAsync<List<CountryDto>>("api/countries");
    }

    public async Task<ResultModel<List<OrganisationDto>>> GetOrganisationsByCountryAsync(Guid countryId)
    {
        return await _apiService.GetAsync<List<OrganisationDto>>($"api/countries/{countryId}/organisations");
    }

    public async Task<ResultModel<List<OrganisationDto>>> GetAllOrganisationsAsync()
    {
        return await _apiService.GetAsync<List<OrganisationDto>>("api/organisations?includeDepartments=true");
    }
    public async Task<ResultModel<List<DepartmentDto>>> GetAllDepartmentsAsync()
    {
        return await _apiService.GetAsync<List<DepartmentDto>>("api/departments");
    }

    public async Task<ResultModel<List<DepartmentDto>>> GetDepartmentsByOrganisationAsync(Guid organisationId)
    {
        return await _apiService.GetAsync<List<DepartmentDto>>($"api/organisations/{organisationId}/departments");
    }

    public async Task<ResultModel<DepartmentDto>> GetDepartmentAsync(Guid departmentId)
    {
        return await _apiService.GetAsync<DepartmentDto>("api/departments", departmentId);
    }

    public async Task<ResultModel<List<PersonDto>>> GetPeopleByDepartmentAsync(Guid departmentId)
    {
        return await _apiService.GetAsync<List<PersonDto>>($"api/departments/{departmentId}/people");
    }

    public async Task<ResultModel<List<PersonDto>>> GetAllPeopleAsync()
    {
        return await _apiService.GetAsync<List<PersonDto>>("api/people");
    }
    public async Task<ResultModel<PersonDto>> GetPersonAsync(Guid personId)
    {
        return await _apiService.GetAsync<PersonDto>("api/people", personId);
    }
    
    public async Task<ResultModel<bool>> DeleteDocumentAsync(Guid documentId)
    {
        return await _apiService.DeleteAsync("api/documents", documentId);
    }
}
