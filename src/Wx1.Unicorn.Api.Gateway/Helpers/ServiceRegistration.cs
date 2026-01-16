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
    internal static void RegisterServices(IServiceCollection services)
    {
        // Register Mapper
        MappingConfig.RegisterMappings();
        // Register services
        services.AddScoped<IAuthenticationService, AuthenticationService>();
        services.AddHttpClient<IApiService, ApiService>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<ILogisticProgressStatusService, LogisticProgressStatusService>();
        services.AddScoped<ILocationsService, LocationsService>();
        services.AddMapster();
    }
}
