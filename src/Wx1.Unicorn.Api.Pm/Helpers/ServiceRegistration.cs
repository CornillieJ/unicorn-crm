using Mapster;
using Wx1.Unicorn.Api.Pm.Core.Services;
using Wx1.Unicorn.Api.Pm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Pm.Mappers;
using Wx1.Unicorn.Api.Pm.Services;
using Wx1.Unicorn.Api.Pm.Services.Interfaces;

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
        // Register services
        services.AddScoped<IFileService, FileService>();
        services.AddScoped<IFileSystem, FileSystem>();
        services.AddScoped<IProjectsService, ProjectsService>();
        services.AddScoped<IClassificationLevelsService, ClassificationLevelsService>();
        services.AddScoped<IDocumentsService, DocumentsService>();
        services.AddScoped<IEventsService, EventsService>();
        services.AddScoped<IDocumentTypesService, DocumentTypesService>();
        services.AddScoped<IMeetingRoomService, MeetingRoomService>();
        services.AddScoped<IMeetingTypesService, MeetingTypesService>();
        services.AddScoped<IMeetingsService, MeetingsService>();
        services.AddScoped<IProgressStatusService, ProgressStatusService>();
        services.AddScoped<IProgressStatusesService, ProgressStatusesService>();
        services.AddScoped<IProjectTypesService, ProjectTypesService>();
        services.AddScoped<IRequestStatusService, RequestStatusService>();
        services.AddScoped<ISecurityLevelsService, SecurityLevelsService>();
        services.AddScoped<ISessionsService, SessionsService>();
        services.AddScoped<ISessionTypeService, SessionTypeService>();
        services.AddScoped<ITopicsService, TopicsService>();
        services.AddMapster();
    }
}
