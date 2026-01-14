using System.ComponentModel;
using System.Net.Http;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Blazor.Services.Api.Interfaces;

public interface ICrmApiService
{
    Task<ResultModel<List<CountryDto>>> GetCountriesAsync();
    Task<ResultModel<List<OrganisationDto>>> GetOrganisationsByCountryAsync(Guid countryId);
    Task<ResultModel<List<OrganisationDto>>> GetAllOrganisationsAsync();
    Task<ResultModel<List<OrganisationTypeDto>>> GetAllOrganisationTypesAsync();
    Task<ResultModel<OrganisationDto>> CreateOrganisationAsync(OrganisationDto organisation);
    Task<ResultModel<OrganisationDto>> UpdateOrganisationAsync(
        Guid organisationId,
        OrganisationDto organisation
    );
    Task<ResultModel<bool>> DeleteOrganisationAsync(Guid organisationId);
    Task<ResultModel<List<DepartmentDto>>> GetAllDepartmentsAsync();
    Task<ResultModel<DepartmentDto>> GetDepartmentAsync(Guid departmentId);
    Task<ResultModel<List<DepartmentDto>>> GetDepartmentsByOrganisationAsync(Guid organisationId);
    Task<ResultModel<DepartmentDto>> CreateDepartmentAsync(DepartmentDto department);
    Task<ResultModel<DepartmentDto>> UpdateDepartmentAsync(
        Guid departmentId,
        DepartmentDto department
    );
    Task<ResultModel<bool>> DeleteDepartmentAsync(Guid departmentId);
    Task<ResultModel<List<PersonDto>>> GetPeopleByDepartmentAsync(Guid departmentId);
    Task<ResultModel<List<PersonDto>>> GetAllPeopleAsync();
    Task<ResultModel<PersonDto>> GetPersonAsync(Guid personId);
    Task<ResultModel<PersonDto>> CreatePersonAsync(PersonDto person);
    Task<ResultModel<bool>> DeletePersonAsync(Guid personId);
    Task<ResultModel<bool>> DeleteDocumentAsync(Guid documentId);

    // Methods to add data
    Task<ResultModel<InsightDto>> AddInsightAsync(Guid personId, InsightDto insight);
    Task<ResultModel<HistoryDto>> AddHistoryAsync(Guid personId, HistoryDto history);
    Task<ResultModel<PersonDto>> UpdatePersonAsync(Guid personId, PersonDto person);

    // Methods to get lookup data
    Task<ResultModel<List<HistoryTypeDto>>> GetAllHistoryTypesAsync();
    Task<ResultModel<List<InsightTypeDto>>> GetAllInsightTypesAsync();
    Task<ResultModel<List<PositionDto>>> GetAllPositionsAsync();
    Task<ResultModel<List<DocumentTypeDto>>> GetAllDocumentTypesAsync();
    Task<ResultModel<List<ServiceDto>>> GetAllServicesAsync();
    Task<ResultModel<List<AmenityDto>>> GetAllAmenitiesAsync();
    Task<ResultModel<PositionDto>> CreatePositionAsync(PositionDto position);
    Task<ResultModel<HistoryTypeDto>> CreateHistoryTypeAsync(HistoryTypeDto historyType);
    Task<ResultModel<InsightTypeDto>> CreateInsightTypeAsync(InsightTypeDto insightType);
    Task<ResultModel<DocumentTypeDto>> CreateDocumentTypeAsync(DocumentTypeDto documentType);
    Task<ResultModel<ServiceDto>> CreateServiceAsync(ServiceDto service);
    Task<ResultModel<ServiceDto>> UpdateServiceAsync(Guid serviceId, ServiceDto service);
    Task<ResultModel<bool>> DeleteServiceAsync(Guid serviceId);
    Task<ResultModel<AmenityDto>> CreateAmenityAsync(AmenityDto amenity);
    Task<ResultModel<List<LicensePlateDto>>> CreateNewLicensePlates(
        Guid personId,
        List<LicensePlateDto> plates
    );
    Task<ResultModel<DocumentDto>> UploadDocumentAsync(MultipartFormDataContent content);
    Task<ResultModel<CountryDto>> UpdateCountryAsync(Guid countryId, CountryDto country);
    Task<ResultModel<CountryDto>> CreateCountryAsync(CountryDto country);
    Task<ResultModel<bool>> DeleteCountryAsync(Guid countryId);
    Task<ResultModel<OrganisationDto>> GetOrganisationByIdAsync(Guid organisationId);
}
