using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;
using Wx1.Unicorn.Blazor.Models.Crm;

namespace Wx1.Unicorn.Blazor.Services.Api.Interfaces;

public interface ICrmApiService
{
    // Country
    Task<List<CountryModel>> GetCountriesAsync();
    Task<CountryModel> CreateCountryAsync(CountryModel country);
    Task<CountryModel> UpdateCountryAsync(Guid countryId, CountryModel country);
    Task<bool> DeleteCountryAsync(Guid countryId);

    // Organisation
    Task<List<OrganisationModel>> GetAllOrganisationsAsync();
    Task<List<OrganisationModel>> GetOrganisationsByCountryAsync(Guid countryId);
    Task<OrganisationModel> GetOrganisationByIdAsync(Guid organisationId);
    Task<OrganisationModel> CreateOrganisationAsync(OrganisationModel organisation);
    Task<OrganisationModel> UpdateOrganisationAsync(
        Guid organisationId,
        OrganisationModel organisation
    );
    Task<bool> DeleteOrganisationAsync(Guid organisationId);

    // OrganisationType
    Task<List<OrganisationTypeModel>> GetAllOrganisationTypesAsync();

    // Department
    Task<List<DepartmentModel>> GetAllDepartmentsAsync();
    Task<List<DepartmentModel>> GetDepartmentsByOrganisationAsync(Guid organisationId);
    Task<DepartmentModel> GetDepartmentAsync(Guid departmentId);
    Task<DepartmentModel> CreateDepartmentAsync(DepartmentModel department);
    Task<DepartmentModel> UpdateDepartmentAsync(Guid departmentId, DepartmentModel department);
    Task<bool> DeleteDepartmentAsync(Guid departmentId);

    // Person
    Task<List<PersonModel>> GetAllPeopleAsync();
    Task<List<PersonModel>> GetPeopleByDepartmentAsync(Guid departmentId);
    Task<List<PersonModel>> GetPeopleByIdsAsync(IEnumerable<Guid> ids);
    Task<PersonModel> GetPersonAsync(Guid personId);
    Task<PersonModel> CreatePersonAsync(PersonModel person);
    Task<PersonModel> UpdatePersonAsync(Guid personId, PersonModel person);
    Task<bool> DeletePersonAsync(Guid personId);

    // Relation
    Task<RelationModel> CreateRelationAsync(RelationModel relation);
    Task<bool> DeleteRelationAsync(Guid relationId);

    // Insight
    Task<List<InsightModel>> GetInsightsByIdsAsync(IEnumerable<Guid> ids);
    Task<InsightModel> AddInsightAsync(Guid personId, InsightModel insight);
    Task<InsightModel> UpdateInsightAsync(Guid insightId, InsightModel insight);
    Task<bool> DeleteInsightAsync(Guid insightId);

    // InsightType
    Task<List<InsightTypeModel>> GetAllInsightTypesAsync();
    Task<InsightTypeModel> CreateInsightTypeAsync(InsightTypeModel insightType);
    Task<bool> DeleteInsightTypeAsync(Guid insightTypeId);

    // History
    Task<List<HistoryModel>> GetHistoriesByIdsAsync(IEnumerable<Guid> ids);
    Task<HistoryModel> AddHistoryAsync(Guid personId, HistoryModel history);
    Task<HistoryModel> UpdateHistoryAsync(Guid historyId, HistoryModel history);
    Task<bool> DeleteHistoryAsync(Guid historyId);

    // HistoryType
    Task<List<HistoryTypeModel>> GetAllHistoryTypesAsync();
    Task<HistoryTypeModel> CreateHistoryTypeAsync(HistoryTypeModel historyType);
    Task<bool> DeleteHistoryTypeAsync(Guid historyTypeId);

    // Position
    Task<List<PositionModel>> GetAllPositionsAsync();
    Task<PositionModel> CreatePositionAsync(PositionModel position);

    // Document
    Task<List<DocumentModel>> GetDocumentsByIdsAsync(IEnumerable<Guid> ids);
    Task<DocumentModel> UploadDocumentAsync(MultipartFormDataContent content);
    Task<bool> DeleteDocumentAsync(Guid documentId);

    // DocumentType
    Task<List<DocumentTypeModel>> GetAllDocumentTypesAsync();
    Task<DocumentTypeModel> CreateDocumentTypeAsync(DocumentTypeModel documentType);
    Task<bool> DeleteDocumentTypeAsync(Guid documentTypeId);

    // Service
    Task<List<ServiceModel>> GetAllServicesAsync();
    Task<ServiceModel> CreateServiceAsync(ServiceModel service);
    Task<ServiceModel> UpdateServiceAsync(Guid serviceId, ServiceModel service);
    Task<bool> DeleteServiceAsync(Guid serviceId);

    // Amenity
    Task<List<AmenityModel>> GetAllAmenitiesAsync();
    Task<AmenityModel> CreateAmenityAsync(AmenityModel amenity);

    // LicensePlate
    Task<List<LicensePlateModel>> CreateNewLicensePlates(
        Guid personId,
        List<LicensePlateModel> plates
    );

    // PointOfContact
    Task<PointOfContactModel> CreatePointOfContactAsync(PointOfContactModel pointOfContact);
    Task<PointOfContactModel> UpdatePointOfContactAsync(
        Guid pointOfContactId,
        PointOfContactModel pointOfContact
    );
    Task<bool> DeletePointOfContactAsync(Guid pointOfContactId);
}
