using MapsterMapper;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Blazor.Exceptions;
using Wx1.Unicorn.Blazor.Extensions;
using Wx1.Unicorn.Blazor.Helpers;
using Wx1.Unicorn.Blazor.Models.Crm;
using Wx1.Unicorn.Blazor.Services.Api.Interfaces;

namespace Wx1.Unicorn.Blazor.Services.Api;

public class CrmApiService : ApiService, ICrmApiService
{
    private readonly IMapper _mapper;

    public CrmApiService(HttpClient httpClient, ITokenService tokenService, IMapper mapper)
        : base(httpClient, tokenService)
    {
        _mapper = mapper;
    }

    #region Country

    public async Task<List<CountryModel>> GetCountriesAsync()
    {
        var result = await GetAsync<List<CountryDto>>("api/countries");
        return _mapper.Map<List<CountryDto>, List<CountryModel>>(result.Data);
    }

    public async Task<CountryModel> CreateCountryAsync(CountryModel country)
    {
        var countryDto = _mapper.Map<CountryModel, CountryDto>(country);
        var result = await PostAsync<CountryDto>("api/countries", countryDto);
        return _mapper.Map<CountryDto, CountryModel>(result.Data);
    }

    public async Task<CountryModel> UpdateCountryAsync(Guid countryId, CountryModel country)
    {
        country.Id = countryId;
        var countryDto = _mapper.Map<CountryModel, CountryDto>(country);
        var result = await PutAsync<CountryDto>("api/countries", countryDto);
        return _mapper.Map<CountryDto, CountryModel>(result.Data);
    }

    public async Task<bool> DeleteCountryAsync(Guid countryId)
    {
        var result = await DeleteAsync("api/countries", countryId);
        return result.IsSuccess;
    }

    #endregion

    #region Organisation

    public async Task<List<OrganisationModel>> GetAllOrganisationsAsync()
    {
        var result = await GetAsync<List<OrganisationDto>>("api/organisations");
        return _mapper.Map<List<OrganisationDto>, List<OrganisationModel>>(result.Data);
    }

    public async Task<List<OrganisationModel>> GetOrganisationsByCountryAsync(Guid countryId)
    {
        var result = await GetAsync<List<OrganisationDto>>(
            $"api/countries/{countryId}/organisations"
        );
        return _mapper.Map<List<OrganisationDto>, List<OrganisationModel>>(result.Data);
    }

    public async Task<OrganisationModel> GetOrganisationByIdAsync(Guid organisationId)
    {
        var result = await GetAsync<OrganisationDto>("api/organisations", organisationId);
        return _mapper.Map<OrganisationDto, OrganisationModel>(result.Data);
    }

    public async Task<OrganisationModel> CreateOrganisationAsync(OrganisationModel organisation)
    {
        var organisationDto = _mapper.Map<OrganisationModel, OrganisationDto>(organisation);
        var result = await PostAsync<OrganisationDto>("api/organisations", organisationDto);
        return _mapper.Map<OrganisationDto, OrganisationModel>(result.Data);
    }

    public async Task<OrganisationModel> UpdateOrganisationAsync(
        Guid organisationId,
        OrganisationModel organisation
    )
    {
        organisation.Id = organisationId;
        var organisationDto = _mapper.Map<OrganisationModel, OrganisationDto>(organisation);
        var result = await PutAsync<OrganisationDto>("api/organisations", organisationDto);
        return _mapper.Map<OrganisationDto, OrganisationModel>(result.Data);
    }

    public async Task<bool> DeleteOrganisationAsync(Guid organisationId)
    {
        var result = await DeleteAsync("api/organisations", organisationId);
        return result.IsSuccess;
    }

    #endregion

    #region OrganisationType

    public async Task<List<OrganisationTypeModel>> GetAllOrganisationTypesAsync()
    {
        var result = await GetAsync<List<OrganisationTypeDto>>("api/organisationtypes");
        return _mapper.Map<List<OrganisationTypeDto>, List<OrganisationTypeModel>>(result.Data);
    }

    #endregion

    #region Department

    public async Task<List<DepartmentModel>> GetAllDepartmentsAsync()
    {
        var result = await GetAsync<List<DepartmentDto>>("api/departments");
        return _mapper.Map<List<DepartmentDto>, List<DepartmentModel>>(result.Data);
    }

    public async Task<List<DepartmentModel>> GetDepartmentsByOrganisationAsync(Guid organisationId)
    {
        var result = await GetAsync<List<DepartmentDto>>(
            $"api/organisations/{organisationId}/departments"
        );
        return _mapper.Map<List<DepartmentDto>, List<DepartmentModel>>(result.Data);
    }

    public async Task<DepartmentModel> GetDepartmentAsync(Guid departmentId)
    {
        var result = await GetAsync<DepartmentDto>("api/departments", departmentId);
        return _mapper.Map<DepartmentDto, DepartmentModel>(result.Data);
    }

    public async Task<DepartmentModel> CreateDepartmentAsync(DepartmentModel department)
    {
        var departmentDto = _mapper.Map<DepartmentModel, DepartmentDto>(department);
        var result = await PostAsync<DepartmentDto>("api/departments", departmentDto);
        return _mapper.Map<DepartmentDto, DepartmentModel>(result.Data);
    }

    public async Task<DepartmentModel> UpdateDepartmentAsync(
        Guid departmentId,
        DepartmentModel department
    )
    {
        department.Id = departmentId;
        var departmentDto = _mapper.Map<DepartmentModel, DepartmentDto>(department);
        var result = await PutAsync<DepartmentDto>("api/departments", departmentDto);
        return _mapper.Map<DepartmentDto, DepartmentModel>(result.Data);
    }

    public async Task<bool> DeleteDepartmentAsync(Guid departmentId)
    {
        var result = await DeleteAsync("api/departments", departmentId);
        return result.IsSuccess;
    }

    #endregion

    #region Person

    public async Task<List<PersonModel>> GetAllPeopleAsync()
    {
        var result = await GetAsync<List<PersonDto>>("api/people");
        return _mapper.Map<List<PersonDto>, List<PersonModel>>(result.Data);
    }

    public async Task<List<PersonModel>> GetPeopleByDepartmentAsync(Guid departmentId)
    {
        var result = await GetAsync<List<PersonDto>>($"api/departments/{departmentId}/people");
        return _mapper.Map<List<PersonDto>, List<PersonModel>>(result.Data);
    }

    public async Task<List<PersonModel>> GetPeopleByIdsAsync(IEnumerable<Guid> ids)
    {
        var result = await GetAsync<List<PersonDto>>($"api/people?{ids.ToQueryListString()}");
        return _mapper.Map<List<PersonDto>, List<PersonModel>>(result.Data);
    }

    public async Task<PersonModel> GetPersonAsync(Guid personId)
    {
        var result = await GetAsync<PersonDto>("api/people", personId);
        return _mapper.Map<PersonDto, PersonModel>(result.Data);
    }

    public async Task<PersonModel> CreatePersonAsync(PersonModel person)
    {
        var personDto = _mapper.Map<PersonModel, PersonDto>(person);
        var result = await PostAsync<PersonDto>("api/people", personDto);
        return _mapper.Map<PersonDto, PersonModel>(result.Data);
    }

    public async Task<PersonModel> UpdatePersonAsync(Guid personId, PersonModel person)
    {
        person.Id = personId;
        var personDto = _mapper.Map<PersonModel, PersonDto>(person);
        var result = await PutAsync<PersonDto>("api/people", personDto);
        return _mapper.Map<PersonDto, PersonModel>(result.Data);
    }

    public async Task<bool> DeletePersonAsync(Guid personId)
    {
        var result = await DeleteAsync("api/people", personId);
        return result.IsSuccess;
    }

    #endregion

    #region Relation

    public async Task<RelationModel> CreateRelationAsync(RelationModel relation)
    {
        var relationDto = _mapper.Map<RelationModel, RelationDto>(relation);
        var result = await PostAsync<RelationDto>("api/relations", relationDto);
        return _mapper.Map<RelationDto, RelationModel>(result.Data);
    }

    public async Task<bool> DeleteRelationAsync(Guid relationId)
    {
        var result = await DeleteAsync("api/relations", relationId);
        return result.IsSuccess;
    }

    #endregion

    #region Insight

    public async Task<List<InsightModel>> GetInsightsByIdsAsync(IEnumerable<Guid> ids)
    {
        if (ids == null || !ids.Any())
            return new List<InsightModel>();

        var result = await GetAsync<List<InsightDto>>($"api/insights?{ids.ToQueryListString()}");
        return _mapper.Map<List<InsightDto>, List<InsightModel>>(result.Data);
    }

    public async Task<InsightModel> AddInsightAsync(Guid personId, InsightModel insight)
    {
        insight.PersonId = personId;
        var insightDto = _mapper.Map<InsightModel, InsightDto>(insight);
        var result = await PostAsync<InsightDto>("api/insights", insightDto);
        return _mapper.Map<InsightDto, InsightModel>(result.Data);
    }

    public async Task<InsightModel> UpdateInsightAsync(Guid insightId, InsightModel insight)
    {
        insight.Id = insightId;
        var insightDto = _mapper.Map<InsightModel, InsightDto>(insight);
        var result = await PutAsync<InsightDto>("api/insights", insightDto);
        return _mapper.Map<InsightDto, InsightModel>(result.Data);
    }

    public async Task<bool> DeleteInsightAsync(Guid insightId)
    {
        var result = await DeleteAsync($"api/insights", insightId);
        return result.IsSuccess;
    }

    #endregion

    #region InsightType

    public async Task<List<InsightTypeModel>> GetAllInsightTypesAsync()
    {
        var result = await GetAsync<List<InsightTypeDto>>("api/insighttypes");
        return _mapper.Map<List<InsightTypeDto>, List<InsightTypeModel>>(result.Data);
    }

    public async Task<InsightTypeModel> CreateInsightTypeAsync(InsightTypeModel insightType)
    {
        var insightTypeDto = _mapper.Map<InsightTypeModel, InsightTypeDto>(insightType);
        var result = await PostAsync<InsightTypeDto>("api/insighttypes", insightTypeDto);
        return _mapper.Map<InsightTypeDto, InsightTypeModel>(result.Data);
    }

    public async Task<bool> DeleteInsightTypeAsync(Guid insightTypeId)
    {
        var result = await DeleteAsync($"api/insighttypes", insightTypeId);
        return result.IsSuccess;
    }

    #endregion

    #region History

    public async Task<List<HistoryModel>> GetHistoriesByIdsAsync(IEnumerable<Guid> ids)
    {
        if (ids == null || !ids.Any())
            return new List<HistoryModel>();

        var result = await GetAsync<List<HistoryDto>>($"api/histories?{ids.ToQueryListString()}");
        return _mapper.Map<List<HistoryDto>, List<HistoryModel>>(result.Data);
    }

    public async Task<HistoryModel> AddHistoryAsync(Guid personId, HistoryModel history)
    {
        history.PersonId = personId;
        var historyDto = _mapper.Map<HistoryModel, HistoryDto>(history);
        var result = await PostAsync<HistoryDto>("api/histories", historyDto);
        return _mapper.Map<HistoryDto, HistoryModel>(result.Data);
    }

    public async Task<HistoryModel> UpdateHistoryAsync(Guid historyId, HistoryModel history)
    {
        history.Id = historyId;
        var historyDto = _mapper.Map<HistoryModel, HistoryDto>(history);
        var result = await PutAsync<HistoryDto>("api/histories", historyDto);
        return _mapper.Map<HistoryDto, HistoryModel>(result.Data);
    }

    public async Task<bool> DeleteHistoryAsync(Guid historyId)
    {
        var result = await DeleteAsync($"api/histories", historyId);
        return result.IsSuccess;
    }

    #endregion

    #region HistoryType

    public async Task<List<HistoryTypeModel>> GetAllHistoryTypesAsync()
    {
        var result = await GetAsync<List<HistoryTypeDto>>("api/historytypes");
        return _mapper.Map<List<HistoryTypeDto>, List<HistoryTypeModel>>(result.Data);
    }

    public async Task<HistoryTypeModel> CreateHistoryTypeAsync(HistoryTypeModel historyType)
    {
        var historyTypeDto = _mapper.Map<HistoryTypeModel, HistoryTypeDto>(historyType);
        var result = await PostAsync<HistoryTypeDto>("api/historytypes", historyTypeDto);
        return _mapper.Map<HistoryTypeDto, HistoryTypeModel>(result.Data);
    }

    public async Task<bool> DeleteHistoryTypeAsync(Guid historyTypeId)
    {
        var result = await DeleteAsync($"api/historytypes", historyTypeId);
        return result.IsSuccess;
    }

    #endregion

    #region Position

    public async Task<List<PositionModel>> GetAllPositionsAsync()
    {
        var result = await GetAsync<List<PositionDto>>("api/positions");
        return _mapper.Map<List<PositionDto>, List<PositionModel>>(result.Data);
    }

    public async Task<PositionModel> CreatePositionAsync(PositionModel position)
    {
        var positionDto = _mapper.Map<PositionModel, PositionDto>(position);
        var result = await PostAsync<PositionDto>("api/positions", positionDto);
        return _mapper.Map<PositionDto, PositionModel>(result.Data);
    }

    #endregion

    #region Document

    public async Task<List<DocumentModel>> GetDocumentsByIdsAsync(IEnumerable<Guid> ids)
    {
        if (ids == null || !ids.Any())
            return new List<DocumentModel>();

        var result = await GetAsync<List<DocumentDto>>($"api/documents?{ids.ToQueryListString()}");
        return _mapper.Map<List<DocumentDto>, List<DocumentModel>>(result.Data);
    }

    public async Task<DocumentModel> UploadDocumentAsync(MultipartFormDataContent content)
    {
        var result = await ErrorHandlingService.TryAsync(async () =>
        {
            TokenService.ApplyTokenToHttpClient(HttpClient);

            var response = await HttpClient.PostAsync("api/documents/upload", content);
            if (!response.IsSuccessStatusCode)
                await HandleErrorResponse(response);
            return await response.Content.ReadFromJsonAsync<DocumentDto>();
        });
        if (result.IsSuccess)
            return _mapper.Map<DocumentDto, DocumentModel>(result.Data);

        return null;
    }

    public async Task<bool> DeleteDocumentAsync(Guid documentId)
    {
        var result = await DeleteAsync("api/documents", documentId);
        return result.IsSuccess;
    }

    #endregion

    #region DocumentType

    public async Task<List<DocumentTypeModel>> GetAllDocumentTypesAsync()
    {
        var result = await GetAsync<List<DocumentTypeDto>>("api/documenttypes");
        return _mapper.Map<List<DocumentTypeDto>, List<DocumentTypeModel>>(result.Data);
    }

    public async Task<DocumentTypeModel> CreateDocumentTypeAsync(DocumentTypeModel documentType)
    {
        var documentTypeDto = _mapper.Map<DocumentTypeModel, DocumentTypeDto>(documentType);
        var result = await PostAsync<DocumentTypeDto>("api/documenttypes", documentTypeDto);
        return _mapper.Map<DocumentTypeDto, DocumentTypeModel>(result.Data);
    }

    public async Task<bool> DeleteDocumentTypeAsync(Guid documentTypeId)
    {
        var result = await DeleteAsync("api/documenttypes", documentTypeId);
        return result.IsSuccess;
    }

    #endregion

    #region Service

    public async Task<List<ServiceModel>> GetAllServicesAsync()
    {
        var result = await GetAsync<List<ServiceDto>>("api/services");
        return _mapper.Map<List<ServiceDto>, List<ServiceModel>>(result.Data);
    }

    public async Task<ServiceModel> CreateServiceAsync(ServiceModel service)
    {
        var serviceDto = _mapper.Map<ServiceModel, ServiceDto>(service);
        var result = await PostAsync<ServiceDto>("api/services", serviceDto);
        return _mapper.Map<ServiceDto, ServiceModel>(result.Data);
    }

    public async Task<ServiceModel> UpdateServiceAsync(Guid serviceId, ServiceModel service)
    {
        service.Id = serviceId;
        var serviceDto = _mapper.Map<ServiceModel, ServiceDto>(service);
        var result = await PutAsync<ServiceDto>("api/services", serviceDto);
        return _mapper.Map<ServiceDto, ServiceModel>(result.Data);
    }

    public async Task<bool> DeleteServiceAsync(Guid serviceId)
    {
        var result = await DeleteAsync("api/services", serviceId);
        return result.IsSuccess;
    }

    #endregion

    #region Amenity

    public async Task<List<AmenityModel>> GetAllAmenitiesAsync()
    {
        var result = await GetAsync<List<AmenityDto>>("api/amenities");
        return _mapper.Map<List<AmenityDto>, List<AmenityModel>>(result.Data);
    }

    public async Task<AmenityModel> CreateAmenityAsync(AmenityModel amenity)
    {
        var amenityDto = _mapper.Map<AmenityModel, AmenityDto>(amenity);
        var result = await PostAsync<AmenityDto>("api/amenities", amenityDto);
        return _mapper.Map<AmenityDto, AmenityModel>(result.Data);
    }

    #endregion

    #region LicensePlate

    public async Task<List<LicensePlateModel>> CreateNewLicensePlates(
        Guid personId,
        List<LicensePlateModel> plates
    )
    {
        var plateDtos = _mapper.Map<List<LicensePlateModel>, List<LicensePlateDto>>(plates);

        var allPlatesResult = await GetAsync<List<LicensePlateDto>>("api/licenseplates");
        if (!allPlatesResult.IsSuccess)
            return [];
        var personResult = await GetAsync<PersonDto>("api/people", personId);
        if (!personResult.IsSuccess)
            return [];

        var newPlates = plateDtos.Where(p => allPlatesResult.Data.All(lp => lp.Plate != p.Plate));
        var existingPlates = plateDtos.Where(p =>
            allPlatesResult.Data.Any(lp => lp.Plate == p.Plate)
        );

        var output = new List<LicensePlateModel>();

        foreach (LicensePlateDto plate in newPlates)
        {
            var result = await PostAsync<LicensePlateDto>("api/licenseplates", plate);
            if (result.IsSuccess)
            {
                var plateToAdd = _mapper.Map<LicensePlateDto, LicensePlateModel>(result.Data);
                output.Add(plateToAdd);
            }
        }
        foreach (var plate in existingPlates)
        {
            var plateToUpdate = allPlatesResult.Data.FirstOrDefault(p => p.Plate == plate.Plate);
            if (plateToUpdate is null)
                continue;

            plateToUpdate.People.ToList().Add(personResult.Data);

            var putResult = await PutAsync<LicensePlateDto>("api/licenseplates", plateToUpdate);
            if (putResult.IsSuccess)
            {
                var plateToAdd = _mapper.Map<LicensePlateDto, LicensePlateModel>(putResult.Data);
                output.Add(plateToAdd);
            }
        }
        return output;
    }

    #endregion

    #region PointOfContact

    public async Task<PointOfContactModel> CreatePointOfContactAsync(
        PointOfContactModel pointOfContact
    )
    {
        var pointOfContactDto = _mapper.Map<PointOfContactModel, PointOfContactDto>(pointOfContact);
        var result = await PostAsync<PointOfContactDto>("api/pointsofcontact", pointOfContactDto);
        return _mapper.Map<PointOfContactDto, PointOfContactModel>(result.Data);
    }

    public async Task<PointOfContactModel> UpdatePointOfContactAsync(
        Guid pointOfContactId,
        PointOfContactModel pointOfContact
    )
    {
        pointOfContact.Id = pointOfContactId;
        var pointOfContactDto = _mapper.Map<PointOfContactModel, PointOfContactDto>(pointOfContact);
        var result = await PutAsync<PointOfContactDto>("api/pointsofcontact", pointOfContactDto);
        return _mapper.Map<PointOfContactDto, PointOfContactModel>(result.Data);
    }

    public async Task<bool> DeletePointOfContactAsync(Guid pointOfContactId)
    {
        var result = await DeleteAsync("api/pointsofcontact", pointOfContactId);
        return result.IsSuccess;
    }

    #endregion
}
