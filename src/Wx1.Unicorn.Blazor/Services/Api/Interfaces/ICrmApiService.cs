using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;
using Wx1.Unicorn.Blazor.Models.Crm;

namespace Wx1.Unicorn.Blazor.Services.Api.Interfaces;

public interface ICrmApiService
{
    Task<List<CountryModel>> GetCountriesAsync();
    Task<List<OrganisationModel>> GetOrganisationsByCountryAsync(Guid countryId);
    Task<List<OrganisationModel>> GetAllOrganisationsAsync();
    Task<List<OrganisationTypeModel>> GetAllOrganisationTypesAsync();
    Task<OrganisationModel> CreateOrganisationAsync(OrganisationModel organisation);
    Task<OrganisationModel> UpdateOrganisationAsync(Guid organisationId, OrganisationModel organisation);
    Task<bool> DeleteOrganisationAsync(Guid organisationId);
    Task<List<DepartmentModel>> GetAllDepartmentsAsync();
    Task<DepartmentModel> GetDepartmentAsync(Guid departmentId);
    Task<List<DepartmentModel>> GetDepartmentsByOrganisationAsync(Guid organisationId);
    Task<DepartmentModel> CreateDepartmentAsync(DepartmentModel department);
    Task<DepartmentModel> UpdateDepartmentAsync(Guid departmentId, DepartmentModel department);
    Task<bool> DeleteDepartmentAsync(Guid departmentId);
    Task<List<PersonModel>> GetPeopleByDepartmentAsync(Guid departmentId);
    Task<List<PersonModel>> GetAllPeopleAsync();
    Task<List<PersonModel>> GetPeopleByIdAsync(IEnumerable<Guid> ids);
    Task<PersonModel> GetPersonAsync(Guid personId);
    Task<PersonModel> CreatePersonAsync(PersonModel person);
    Task<bool> DeletePersonAsync(Guid personId);
    Task<bool> DeleteDocumentAsync(Guid documentId);
    
    // Methods to add data
    Task<InsightModel> AddInsightAsync(Guid personId, InsightModel insight);
    Task<HistoryModel> AddHistoryAsync(Guid personId, HistoryModel history);
    Task<PersonModel> UpdatePersonAsync(Guid personId, PersonModel person);
    
    // Methods to get lookup data
    Task<List<HistoryTypeModel>> GetAllHistoryTypesAsync();
    Task<List<InsightTypeModel>> GetAllInsightTypesAsync();
    Task<List<PositionModel>> GetAllPositionsAsync();
    Task<List<DocumentTypeModel>> GetAllDocumentTypesAsync();
    Task<List<ServiceModel>> GetAllServicesAsync();
    Task<List<AmenityModel>> GetAllAmenitiesAsync();
    Task<PositionModel> CreatePositionAsync(PositionModel position);
    Task<HistoryTypeModel> CreateHistoryTypeAsync(HistoryTypeModel historyType);
    Task<InsightTypeModel> CreateInsightTypeAsync(InsightTypeModel insightType);
    Task<DocumentTypeModel> CreateDocumentTypeAsync(DocumentTypeModel documentType);
    Task<ServiceModel> CreateServiceAsync(ServiceModel service);
    Task<ServiceModel> UpdateServiceAsync(Guid serviceId, ServiceModel service);
    Task<bool> DeleteServiceAsync(Guid serviceId);
    Task<AmenityModel> CreateAmenityAsync(AmenityModel amenity);
    Task<List<LicensePlateModel>> CreateNewLicensePlates(Guid personId, List<LicensePlateModel> plates);
    Task<DocumentModel> UploadDocumentAsync(MultipartFormDataContent content);
    Task<CountryModel> UpdateCountryAsync(Guid countryId, CountryModel country);
    Task<CountryModel> CreateCountryAsync(CountryModel country);
    Task<bool> DeleteCountryAsync(Guid countryId);
    Task<OrganisationModel> GetOrganisationByIdAsync(Guid organisationId);
    
    // Relation methods
    Task<RelationModel> CreateRelationAsync(RelationModel relation);
    Task<bool> DeleteRelationAsync(Guid relationId);
}

