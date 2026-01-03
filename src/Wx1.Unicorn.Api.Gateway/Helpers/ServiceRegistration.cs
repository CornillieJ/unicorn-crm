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
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<ITopicsService, TopicsService>();
        services.AddScoped<IPeopleDocumentTypesService, PeopleDocumentTypesService>();
    }
}
