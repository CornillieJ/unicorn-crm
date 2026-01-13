using System.Net.Http.Headers;
using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;
using Wx1.Unicorn.Blazor.Services.Api.Interfaces;
using Wx1.Unicorn.Blazor.Exceptions;
using Wx1.Unicorn.Blazor.Extensions;
using Wx1.Unicorn.Blazor.Helpers;

namespace Wx1.Unicorn.Blazor.Services.Api;

public class PMApiService : ApiService, IPMApiService
{
    public PMApiService(HttpClient httpClient, ITokenService tokenService) : base(httpClient, tokenService)
    {
    }

    public async Task<ResultModel<List<EventDto>>> GetAllEventsAsync()
    {
        return await GetAsync<List<EventDto>>("api/events");
    }

    public async Task<ResultModel<EventDto>> GetEventAsync(Guid eventId)
    {
        return await GetAsync<EventDto>("api/events", eventId);
    }

    public async Task<ResultModel<List<MeetingDto>>> GetMeetingsByEventAsync(Guid eventId)
    {
        return await GetAsync<List<MeetingDto>>($"api/events/{eventId}/meetings");
    }

    public async Task<ResultModel<MeetingDto>> GetMeetingAsync(Guid meetingId)
    {
        return await GetAsync<MeetingDto>("api/meetings", meetingId);
    }

    public async Task<ResultModel<ProjectDto>> GetProjectAsync(Guid projectId)
    {
        return await GetAsync<ProjectDto>("api/projects", projectId);
    }

    public async Task<ResultModel<List<ProjectDto>>> GetAllProjectsAsync()
    {
        return await GetAsync<List<ProjectDto>>("api/projects");
    }
    public async Task<ResultModel<List<MeetingDto>>> GetAllMeetingsAsync()
    {
        return await GetAsync<List<MeetingDto>>("api/meetings");
    }
}
