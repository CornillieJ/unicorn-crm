using Mapster;
using Wx1.Unicorn.Api.Crm.Core.Services;
using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Helpers;

internal static class ServiceRegistration
{
    /// <summary>
    /// This is the method where we add our services to the DI container
    /// This way we keep our program.cs clean
    /// </summary>
    /// <param name="services"></param>
    /// <returns>The builder to allow method chaining</returns>
    internal static void RegisterServices(IServiceCollection services)
    {
        // Register services
        MappingConfig.RegisterMappings();
        services.AddMapster();
        RegisterMappers(services);
        
        // Register services
        services.AddScoped<ILicensePlatesService, LicensePlatesService>();
        services.AddScoped<IClearanceLevelService, ClearanceLevelsService>();
        services.AddScoped<ICountriesService, CountriesService>();
        services.AddScoped<IDepartmentsService, DepartmentsService>();
        services.AddScoped<IDocumentTypesService, DocumentTypesService>();
        services.AddScoped<IDocumentsService, DocumentsService>();
        services.AddScoped<IHistoriesService, HistoriesService>();
        services.AddScoped<IHistoryTypesService, HistoryTypesService>();
        services.AddScoped<IInsightsService, InsightsService>();
        services.AddScoped<IInsightTypesService, InsightTypesService>();
        services.AddScoped<IOrganisationsService, OrganisationsService>();
        services.AddScoped<IOrganisationTypesService, OrganisationTypesService>();
        services.AddScoped<IPeopleService, PeopleService>();
        services.AddScoped<IPointsOfContactService, PointsOfContactService>();
        services.AddScoped<IPositionsService, PositionsService>();
        services.AddScoped<IRelationsService, RelationsService>();
        services.AddScoped<IServicesService, ServicesService>();
    }

    /// <summary>
    /// Register mappers
    /// </summary>
    /// <param name="services"></param>
    private static void RegisterMappers(IServiceCollection services)
    {
        //no dependencies
        services.AddScoped<IMapper<Amenity, AmenityDto>, AmenityMapper>();
        services.AddScoped<IMapper<ClearanceLevel, ClearanceLevelDto>, ClearanceLevelMapper>();
        services.AddScoped<IMapper<Country, CountryDto>, CountryMapper>();
        services.AddScoped<IMapper<DocumentType, DocumentTypeDto>, DocumentTypeMapper>();
        services.AddScoped<IMapper<HistoryType, HistoryTypeDto>, HistoryTypeMapper>();
        services.AddScoped<IMapper<InsightType, InsightTypeDto>, InsightTypeMapper>();
        services.AddScoped<IMapper<LicensePlate, LicensePlateDto>, LicensePlateMapper>();
        services.AddScoped<
            IMapper<OrganisationType, OrganisationTypeDto>,
            OrganisationTypeMapper
        >();
        services.AddScoped<IMapper<Position, PositionDto>, PositionMapper>();
        services.AddScoped<IMapper<ApplicationUser, ApplicationUserDto>, ApplicationUserMapper>();

        //with dependencies
        services.AddScoped<IMapper<Organisation, OrganisationDto>, OrganisationMapper>();
        services.AddScoped<IMapper<Service, ServiceDto>, ServiceMapper>();
        services.AddScoped<IMapper<Department, DepartmentDto>, DepartmentMapper>();
        services.AddScoped<IMapper<Person, PersonDto>, PersonMapper>();
        services.AddScoped<IMapper<Document, DocumentDto>, DocumentMapper>();
        services.AddScoped<IMapper<History, HistoryDto>, HistoryMapper>();
        services.AddScoped<IMapper<Insight, InsightDto>, InsightMapper>();
        services.AddScoped<IMapper<PointOfContact, PointOfContactDto>, PointOfContactMapper>();
        services.AddScoped<IMapper<Relation, RelationDto>, RelationMapper>();
    }
}
