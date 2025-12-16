using Mapster;
using Microsoft.AspNetCore.Authentication;
using Wx1.Unicorn.Api.Pm.Core.Services;
using Wx1.Unicorn.Api.Pm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Pm.Mappers;

namespace Wx1.Unicorn.Api.Pm.Helpers;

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
        services.AddMapster();
        // Register services
        services.AddScoped<IMeetingsService, MeetingsService>();
        
    }
}
