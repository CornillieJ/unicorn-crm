using Mapster;
using Wx1.Unicorn.Api.Crm.Core.Services;
using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Crm.Services;
using Wx1.Unicorn.Api.Crm.Services.Interfaces;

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
        RegisterMappers(services);

        // Register services
        services.AddScoped<IFileService, FileService>();
        services.AddScoped<IFileSystem, FileSystem>();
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
        services.AddScoped<IAmenitiesService, AmenitiesService>();
    }

    /// <summary>
    /// Register mappers
    /// </summary>
    /// <param name="services"></param>
    private static void RegisterMappers(IServiceCollection services)
    {
        MappingConfig.RegisterMappings();
        services.AddMapster();
    }
}
