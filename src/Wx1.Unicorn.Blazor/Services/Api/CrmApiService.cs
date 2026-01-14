using System.Net.Http;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Shared;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;
using Wx1.Unicorn.Blazor.Exceptions;
using Wx1.Unicorn.Blazor.Extensions;
using Wx1.Unicorn.Blazor.Helpers;
using Wx1.Unicorn.Blazor.Services.Api.Interfaces;

namespace Wx1.Unicorn.Blazor.Services.Api;

public class CrmApiService : ApiService, ICrmApiService
{
    public CrmApiService(HttpClient httpClient, ITokenService tokenService)
        : base(httpClient, tokenService) { }

    public async Task<ResultModel<List<CountryDto>>> GetCountriesAsync()
    {
        return await GetAsync<List<CountryDto>>("api/countries");
    }

    public async Task<ResultModel<List<OrganisationDto>>> GetOrganisationsByCountryAsync(
        Guid countryId
    )
    {
        return await GetAsync<List<OrganisationDto>>($"api/countries/{countryId}/organisations");
    }

    public async Task<ResultModel<List<OrganisationDto>>> GetAllOrganisationsAsync()
    {
        return await GetAsync<List<OrganisationDto>>("api/organisations?includeDepartments=true");
    }

    public async Task<ResultModel<List<OrganisationTypeDto>>> GetAllOrganisationTypesAsync()
    {
        return await GetAsync<List<OrganisationTypeDto>>("api/organisationtypes");
    }

    public async Task<ResultModel<OrganisationDto>> CreateOrganisationAsync(
        OrganisationDto organisation
    )
    {
        return await PostAsync<OrganisationDto>("api/organisations", organisation);
    }

    public async Task<ResultModel<OrganisationDto>> UpdateOrganisationAsync(
        Guid organisationId,
        OrganisationDto organisation
    )
    {
        organisation.Id = organisationId;
        return await PutAsync<OrganisationDto>("api/organisations", organisation);
    }

    public async Task<ResultModel<bool>> DeleteOrganisationAsync(Guid organisationId)
    {
        return await DeleteAsync("api/organisations", organisationId);
    }

    public async Task<ResultModel<List<DepartmentDto>>> GetAllDepartmentsAsync()
    {
        return await GetAsync<List<DepartmentDto>>("api/departments");
    }

    public async Task<ResultModel<List<DepartmentDto>>> GetDepartmentsByOrganisationAsync(
        Guid organisationId
    )
    {
        return await GetAsync<List<DepartmentDto>>(
            $"api/organisations/{organisationId}/departments"
        );
    }

    public async Task<ResultModel<DepartmentDto>> GetDepartmentAsync(Guid departmentId)
    {
        return await GetAsync<DepartmentDto>("api/departments", departmentId);
    }

    public async Task<ResultModel<DepartmentDto>> CreateDepartmentAsync(DepartmentDto department)
    {
        return await PostAsync<DepartmentDto>("api/departments", department);
    }

    public async Task<ResultModel<DepartmentDto>> UpdateDepartmentAsync(
        Guid departmentId,
        DepartmentDto department
    )
    {
        department.Id = departmentId;
        return await PutAsync<DepartmentDto>("api/departments", department);
    }

    public async Task<ResultModel<bool>> DeleteDepartmentAsync(Guid departmentId)
    {
        return await DeleteAsync("api/departments", departmentId);
    }

    public async Task<ResultModel<List<PersonDto>>> GetPeopleByDepartmentAsync(Guid departmentId)
    {
        return await GetAsync<List<PersonDto>>($"api/departments/{departmentId}/people");
    }

    public async Task<ResultModel<List<PersonDto>>> GetAllPeopleAsync()
    {
        return await GetAsync<List<PersonDto>>("api/people");
    }

    public async Task<ResultModel<PersonDto>> GetPersonAsync(Guid personId)
    {
        return await GetAsync<PersonDto>("api/people", personId);
    }

    public Task<ResultModel<PersonDto>> CreatePersonAsync(PersonDto person)
    {
        return PostAsync<PersonDto>("api/people", person);
    }

    public Task<ResultModel<bool>> DeletePersonAsync(Guid personId)
    {
        return DeleteAsync("api/people", personId);
    }

    public async Task<ResultModel<bool>> DeleteDocumentAsync(Guid documentId)
    {
        return await DeleteAsync("api/documents", documentId);
    }

    public async Task<ResultModel<InsightDto>> AddInsightAsync(Guid personId, InsightDto insight)
    {
        insight.PersonId = personId;
        return await PostAsync<InsightDto>("api/insights", insight);
    }

    public async Task<ResultModel<HistoryDto>> AddHistoryAsync(Guid personId, HistoryDto history)
    {
        history.PersonId = personId;
        return await PostAsync<HistoryDto>("api/histories", history);
    }

    public async Task<ResultModel<PersonDto>> UpdatePersonAsync(Guid personId, PersonDto person)
    {
        person.Id = personId;
        return await PutAsync<PersonDto>("api/people", person);
    }

    // Methods to get lookup data
    public async Task<ResultModel<List<HistoryTypeDto>>> GetAllHistoryTypesAsync()
    {
        return await GetAsync<List<HistoryTypeDto>>("api/historytypes");
    }

    public async Task<ResultModel<List<InsightTypeDto>>> GetAllInsightTypesAsync()
    {
        return await GetAsync<List<InsightTypeDto>>("api/insighttypes");
    }

    public async Task<ResultModel<List<PositionDto>>> GetAllPositionsAsync()
    {
        return await GetAsync<List<PositionDto>>("api/positions");
    }

    public async Task<ResultModel<List<DocumentTypeDto>>> GetAllDocumentTypesAsync()
    {
        return await GetAsync<List<DocumentTypeDto>>("api/documenttypes");
    }

    public async Task<ResultModel<List<ServiceDto>>> GetAllServicesAsync()
    {
        return await GetAsync<List<ServiceDto>>("api/services");
    }

    public async Task<ResultModel<List<AmenityDto>>> GetAllAmenitiesAsync()
    {
        return await GetAsync<List<AmenityDto>>("api/amenities");
    }

    public async Task<ResultModel<PositionDto>> CreatePositionAsync(PositionDto position)
    {
        return await PostAsync<PositionDto>("api/positions", position);
    }

    public async Task<ResultModel<HistoryTypeDto>> CreateHistoryTypeAsync(
        HistoryTypeDto historyType
    )
    {
        return await PostAsync<HistoryTypeDto>("api/historytypes", historyType);
    }

    public async Task<ResultModel<InsightTypeDto>> CreateInsightTypeAsync(
        InsightTypeDto insightType
    )
    {
        return await PostAsync<InsightTypeDto>("api/insighttypes", insightType);
    }

    public async Task<ResultModel<DocumentTypeDto>> CreateDocumentTypeAsync(
        DocumentTypeDto documentType
    )
    {
        return await PostAsync<DocumentTypeDto>("api/documenttypes", documentType);
    }

    public async Task<ResultModel<ServiceDto>> CreateServiceAsync(ServiceDto service)
    {
        return await PostAsync<ServiceDto>("api/services", service);
    }

    public async Task<ResultModel<ServiceDto>> UpdateServiceAsync(
        Guid serviceId,
        ServiceDto service
    )
    {
        service.Id = serviceId;
        return await PutAsync<ServiceDto>("api/services", service);
    }

    public async Task<ResultModel<bool>> DeleteServiceAsync(Guid serviceId)
    {
        return await DeleteAsync("api/services", serviceId);
    }

    public async Task<ResultModel<AmenityDto>> CreateAmenityAsync(AmenityDto amenity)
    {
        return await PostAsync<AmenityDto>("api/amenities", amenity);
    }

    public async Task<ResultModel<List<LicensePlateDto>>> CreateNewLicensePlates(
        Guid personId,
        List<LicensePlateDto> plates
    )
    {
        var allPlatesResult = await GetAsync<List<LicensePlateDto>>("api/licenseplates");
        if (!allPlatesResult.IsSuccess)
            return ResultModel<List<LicensePlateDto>>.Failure(
                allPlatesResult.ErrorType,
                allPlatesResult.Errors
            );
        var personResult = await GetAsync<PersonDto>("api/people", personId);
        if (!personResult.IsSuccess)
            return ResultModel<List<LicensePlateDto>>.Failure(
                personResult.ErrorType,
                personResult.Errors
            );

        var newPlates = plates.Where(p => allPlatesResult.Data.All(lp => lp.Plate != p.Plate));
        var existingPlates = plates.Where(p => allPlatesResult.Data.Any(lp => lp.Plate == p.Plate));

        var output = new List<LicensePlateDto>();

        foreach (var plate in newPlates)
        {
            var result = await PostAsync<LicensePlateDto>("api/licenseplates", plate);
            if (result.IsSuccess)
                output.Add(result.Data);
        }
        foreach (var plate in existingPlates)
        {
            var plateToUpdate = allPlatesResult.Data.FirstOrDefault(p => p.Plate == plate.Plate);
            if (plateToUpdate is null)
                continue;

            plateToUpdate.People.ToList().Add(personResult.Data);

            var putResult = await PutAsync<LicensePlateDto>("api/licenseplates", plateToUpdate);
            if (putResult.IsSuccess)
                output.Add(putResult.Data);
        }
        return new ResultModel<List<LicensePlateDto>>(output);
    }

    public async Task<ResultModel<DocumentDto>> UploadDocumentAsync(
        MultipartFormDataContent content
    )
    {
        return await ErrorHandlingService.TryAsync(async () =>
        {
            TokenService.ApplyTokenToHttpClient(HttpClient);

            var response = await HttpClient.PostAsync("api/documents/upload", content);
            if (!response.IsSuccessStatusCode)
                await HandleErrorResponse(response);
            return await response.Content.ReadFromJsonAsync<DocumentDto>();
        });
    }

    public async Task<ResultModel<CountryDto>> UpdateCountryAsync(
        Guid countryId,
        CountryDto country
    )
    {
        country.Id = countryId;
        return await PutAsync<CountryDto>("api/countries", country);
    }

    public async Task<ResultModel<CountryDto>> CreateCountryAsync(CountryDto country)
    {
        return await PostAsync<CountryDto>("api/countries", country);
    }

    public async Task<ResultModel<bool>> DeleteCountryAsync(Guid countryId)
    {
        return await DeleteAsync("api/countries", countryId);
    }

    public async Task<ResultModel<OrganisationDto>> GetOrganisationByIdAsync(Guid organisationId)
    {
        return await GetAsync<OrganisationDto>("api/organisations", organisationId);
    }
}
