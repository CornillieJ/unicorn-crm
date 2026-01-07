using Microsoft.AspNetCore.Authentication;
using Wx1.Unicorn.Api.Crm.Core.Services;
using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Gateway.Core.Services;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Gateway.Core.Services.Interfaces;
//using HistoryTypesService = Wx1.Unicorn.Api.Gateway.Core.Services.HistoryTypesService;
//using IHistoryTypesService = Wx1.Unicorn.Api.Gateway.Core.Services.Interfaces.IHistoryTypesService;
//using IInsightTypesService = Wx1.Unicorn.Api.Gateway.Core.Services.Interfaces.IInsightTypesService;
//using ILicensePlatesService = Wx1.Unicorn.Api.Gateway.Core.Services.Interfaces.ILicensePlatesService;
//using InsightTypesService = Wx1.Unicorn.Api.Gateway.Core.Services.InsightTypesService;
//using IOrganisationTypesService = Wx1.Unicorn.Api.Gateway.Core.Services.Interfaces.IOrganisationTypesService;
//using IPointsOfContactService = Wx1.Unicorn.Api.Gateway.Core.Services.Interfaces.IPointsOfContactService;
//using IPositionsService = Wx1.Unicorn.Api.Gateway.Core.Services.Interfaces.IPositionsService;
//using LicensePlatesService = Wx1.Unicorn.Api.Gateway.Core.Services.LicensePlatesService;
//using OrganisationTypesService = Wx1.Unicorn.Api.Gateway.Core.Services.OrganisationTypesService;
//using PointsOfContactService = Wx1.Unicorn.Api.Gateway.Core.Services.PointsOfContactService;
//using PositionsService = Wx1.Unicorn.Api.Gateway.Core.Services.PositionsService;

namespace Wx1.Unicorn.Api.Gateway.Helpers;

internal static class ServiceRegistration
{
    /// <summary>
    /// This is the method where we add our services to the DI container
    /// This way we keep our program.cs clean
    /// </summary>
    /// <param name="builder"></param>
    /// <returns>The builder to allow method chaining</returns>
    internal static void RegisterServices(IServiceCollection services)
    {
        // Register services
        services.AddScoped<IAuthenticationService, AuthenticationService>();
        services.AddScoped<IApiService, ApiService>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<ITopicsService, TopicsService>();
        services.AddScoped<IPeopleDocumentTypesService, PeopleDocumentTypesService>();
        services.AddScoped<IAmenitiesService, AmenitiesService>();
        services.AddScoped<IPeopleDocumentsService, PeopleDocumentsService>();
        services.AddScoped<IHistoriesService, HistoriesService>();
        //services.AddScoped<IHistoryTypesService, HistoryTypesService>();
        services.AddScoped<IInsightsService, InsightsService>();
        //services.AddScoped<IInsightTypesService, InsightTypesService>();
        //services.AddScoped<ILicensePlatesService, LicensePlatesService>();
        //services.AddScoped<IOrganisationTypesService, OrganisationTypesService>();
        //services.AddScoped<IPointsOfContactService, PointsOfContactService>();
        services.AddScoped<IPMDocumentsService, PMDocumentsService>();
        services.AddScoped<IPMDocumentTypesService, PMDocumentTypesService>();
        services.AddScoped<IMeetingTypesService, MeetingTypesService>();
        services.AddScoped<ISessionTypesService, SessionTypesService>();
        services.AddScoped<IMeetingRoomsService, MeetingRoomsService>();
        services.AddScoped<IProgressStatusesService, ProgressStatusesService>();
        services.AddScoped<IProjectTypesService, ProjectTypesService>();
        services.AddScoped<ISecurityLevelsService, SecurityLevelsService>();
        services.AddScoped<ISessionsService, SessionsService>();
        //services.AddScoped<IPositionsService, PositionsService>();
    }
}
