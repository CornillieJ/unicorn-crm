using Microsoft.AspNetCore.Authentication;
using Wx1.Unicorn.Api.Gateway.Core.Services;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Gateway.Core.Services.Interfaces;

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
        services.AddScoped<ICrmApiService, CrmApiService>();
        services.AddScoped<IPmApiService, PmApiService>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<ITopicsService, TopicsService>();
        services.AddScoped<IPeopleDocumentTypesService, PeopleDocumentTypesService>();
        services.AddScoped<IPeopleDocumentsService, PeopleDocumentsService>();
        services.AddScoped<IHistoryTypesService, HistoryTypesService>();
        services.AddScoped<IInsightTypesService, InsightTypesService>();
        services.AddScoped<ILicensePlatesService, LicensePlatesService>();
        services.AddScoped<IOrganisationTypesService, OrganisationTypesService>();
        services.AddScoped<IPointsOfContactService, PointsOfContactService>();
        services.AddScoped<IPMDocumentsService, PMDocumentsService>();
        services.AddScoped<IPMDocumentTypesService, PMDocumentTypesService>();
        services.AddScoped<IMeetingTypesService, MeetingTypesService>();
        services.AddScoped<ISessionTypesService, SessionTypesService>();
        services.AddScoped<IMeetingRoomsService, MeetingRoomsService>();
        services.AddScoped<IProgressStatusesService, ProgressStatusesService>();
        services.AddScoped<IProjectTypesService, ProjectTypesService>();
        services.AddScoped<ISecurityLevelsService, SecurityLevelsService>();
        services.AddScoped<ISessionsService, SessionsService>();
        services.AddScoped<IPositionsService, PositionsService>();
        services.AddScoped<IRequestStatusesService, RequestStatusesService>();
    }
}
