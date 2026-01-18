using Mapster;
using Microsoft.AspNetCore.Authentication;
using Wx1.Unicorn.Api.Gateway.Core.Services;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Gateway.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Gateway.Mapper;

namespace Wx1.Unicorn.Api.Gateway.Helpers;

internal static class ServiceRegistration
{
    /// <summary>
    /// This is the method where we add our services to the DI container
    /// This way we keep our program.cs clean
    /// </summary>
    /// <param name="builder"></param>
    /// <returns>The builder to allow method chaining</returns>
    internal static void RegisterServices(WebApplicationBuilder builder)
    {
        var services = builder.Services;

        // Register Mapper
        RegisterMappers(services);

        // Register services
        services.AddScoped<IAuthenticationService, AuthenticationService>();
        services.AddScoped<IApiService, ApiService>();
        services.AddScoped<ICrmApiService, ApiService>();
        services.AddScoped<IPmApiService, ApiService>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IMeetingService, MeetingsService>();
        services.AddHttpClient<ICrmApiService, ApiService>(client =>
        {
            client.BaseAddress = new Uri(
                builder.Configuration["CRMApiSettings:BaseUrl"] ?? "https://localhost:44340"
            );
        });
        services.AddHttpClient<IPmApiService, ApiService>(client =>
        {
            client.BaseAddress = new Uri(
                builder.Configuration["PMApiSettings:BaseUrl"] ?? "https://localhost:7259"
            );
        });
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IMeetingService, MeetingsService>();
        services.AddScoped<ILogisticProgressStatusService, LogisticProgressStatusService>();
        services.AddScoped<ILogisticTypesService, LogisticTypesService>();
        services.AddScoped<ILogisticService, LogisticService>();
        services.AddScoped<ILocationsService, LocationsService>();
        services.AddScoped<ICountriesService, CountriesService>();
        services.AddScoped<IProjectsService, ProjectsService>();
    }

    private static void RegisterMappers(IServiceCollection services)
    {
        MappingConfig.RegisterMappings();
        services.AddMapster();
        services.AddScoped<IPeopleService, PeopleService>();
    }
}
