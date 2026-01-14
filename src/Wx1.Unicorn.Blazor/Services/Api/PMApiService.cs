using System.Net.Http.Headers;
using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;
using Wx1.Unicorn.Blazor.Exceptions;
using Wx1.Unicorn.Blazor.Extensions;
using Wx1.Unicorn.Blazor.Helpers;
using Wx1.Unicorn.Blazor.Services.Api.Interfaces;

namespace Wx1.Unicorn.Blazor.Services.Api;

public class PMApiService : ApiService, IPMApiService
{
    public PMApiService(HttpClient httpClient, ITokenService tokenService)
        : base(httpClient, tokenService) { }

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

    public async Task<ResultModel<SessionDto>> GetSessionAsync(Guid id)
    {
        return await GetAsync<SessionDto>($"api/sessions/{id}");
    }

    public async Task<ResultModel<List<SessionDto>>> GetSessionsByIdsAsync(List<Guid> sessionIds)
    {
        if (sessionIds == null || sessionIds.Count == 0)
            return ResultModel<List<SessionDto>>.Success(new List<SessionDto>());

        var queryString = string.Join("&", sessionIds.Select(id => $"ids={id}"));
        return await GetAsync<List<SessionDto>>($"api/sessions?{queryString}");
    }

    public async Task<ResultModel<EventDto>> CreateEventAsync(EventDto eventDto)
    {
        return await PostAsync<EventDto>("api/events", eventDto);
    }

    public async Task<ResultModel<EventDto>> UpdateEventAsync(Guid eventId, EventDto eventDto)
    {
        eventDto.Id = eventId;
        return await PutAsync<EventDto>("api/events", eventDto);
    }

    public async Task<ResultModel<bool>> DeleteEventAsync(Guid eventId)
    {
        return await DeleteAsync("api/events", eventId);
    }

    public async Task<ResultModel<MeetingDto>> CreateMeetingAsync(MeetingDto meetingDto)
    {
        return await PostAsync<MeetingDto>("api/meetings", meetingDto);
    }

    public async Task<ResultModel<MeetingDto>> UpdateMeetingAsync(
        Guid meetingId,
        MeetingDto meetingDto
    )
    {
        meetingDto.Id = meetingId;
        return await PutAsync<MeetingDto>("api/meetings", meetingDto);
    }

    public async Task<ResultModel<bool>> DeleteMeetingAsync(Guid meetingId)
    {
        return await DeleteAsync("api/meetings", meetingId);
    }

    public async Task<ResultModel<ProjectDto>> CreateProjectAsync(ProjectDto projectDto)
    {
        return await PostAsync<ProjectDto>("api/projects", projectDto);
    }

    public async Task<ResultModel<ProjectDto>> UpdateProjectAsync(
        Guid projectId,
        ProjectDto projectDto
    )
    {
        projectDto.Id = projectId;
        return await PutAsync<ProjectDto>("api/projects", projectDto);
    }

    public async Task<ResultModel<bool>> DeleteProjectAsync(Guid projectId)
    {
        return await DeleteAsync("api/projects", projectId);
    }

    public async Task<ResultModel<SessionDto>> CreateSessionAsync(SessionDto sessionDto)
    {
        return await PostAsync<SessionDto>("api/sessions", sessionDto);
    }

    public async Task<ResultModel<SessionDto>> UpdateSessionAsync(
        Guid sessionId,
        SessionDto sessionDto
    )
    {
        sessionDto.Id = sessionId;
        return await PutAsync<SessionDto>("api/sessions", sessionDto);
    }

    public async Task<ResultModel<bool>> DeleteSessionAsync(Guid sessionId)
    {
        return await DeleteAsync("api/sessions", sessionId);
    }

    // Type methods
    public async Task<ResultModel<List<SessionTypeDto>>> GetAllSessionTypesAsync()
    {
        return await GetAsync<List<SessionTypeDto>>("api/sessiontypes");
    }

    public async Task<ResultModel<SessionTypeDto>> CreateSessionTypeAsync(
        SessionTypeDto sessionTypeDto
    )
    {
        return await PostAsync<SessionTypeDto>("api/sessiontypes", sessionTypeDto);
    }

    public async Task<ResultModel<List<ProgressStatusDto>>> GetAllProgressStatusesAsync()
    {
        return await GetAsync<List<ProgressStatusDto>>("api/progressstatuses");
    }

    public async Task<ResultModel<ProgressStatusDto>> CreateProgressStatusAsync(
        ProgressStatusDto progressStatusDto
    )
    {
        return await PostAsync<ProgressStatusDto>("api/progressstatuses", progressStatusDto);
    }

    public async Task<ResultModel<List<RequestStatusDto>>> GetAllRequestStatusesAsync()
    {
        return await GetAsync<List<RequestStatusDto>>("api/requeststatuses");
    }

    public async Task<ResultModel<RequestStatusDto>> CreateRequestStatusAsync(
        RequestStatusDto requestStatusDto
    )
    {
        return await PostAsync<RequestStatusDto>("api/requeststatuses", requestStatusDto);
    }

    public async Task<ResultModel<List<MeetingTypeDto>>> GetAllMeetingTypesAsync()
    {
        return await GetAsync<List<MeetingTypeDto>>("api/meetingtypes");
    }

    public async Task<ResultModel<List<ProjectTypeDto>>> GetAllProjectTypesAsync()
    {
        return await GetAsync<List<ProjectTypeDto>>("api/projecttypes");
    }

    public async Task<ResultModel<List<ProgressStatusDto>>> GetAllProjectStatusesAsync()
    {
        return await GetAsync<List<ProgressStatusDto>>("api/progressstatuses");
    }

    public async Task<ResultModel<List<TopicDto>>> GetAllTopicsAsync()
    {
        return await GetAsync<List<TopicDto>>("api/topics");
    }

    public async Task<ResultModel<TopicDto>> CreateTopicAsync(TopicDto topicDto)
    {
        return await PostAsync<TopicDto>("api/topics", topicDto);
    }

    public async Task<ResultModel<List<MeetingRoomDto>>> GetAllMeetingRoomsAsync()
    {
        return await GetAsync<List<MeetingRoomDto>>("api/meetingrooms");
    }

    public async Task<ResultModel<MeetingTypeDto>> CreateMeetingTypeAsync(
        MeetingTypeDto meetingTypeDto
    )
    {
        return await PostAsync<MeetingTypeDto>("api/meetingtypes", meetingTypeDto);
    }

    public async Task<ResultModel<List<ClassificationLevelDto>>> GetAllClassificationLevelsAsync()
    {
        return await GetAsync<List<ClassificationLevelDto>>("api/classificationlevels");
    }

    public async Task<ResultModel<List<SecurityLevelDto>>> GetAllSecurityLevelsAsync()
    {
        return await GetAsync<List<SecurityLevelDto>>("api/securitylevels");
    }

    public async Task<ResultModel<bool>> DeleteDocumentAsync(Guid documentId)
    {
        return await DeleteAsync("api/documents", documentId);
    }

    public async Task<ResultModel<DocumentDto>> UploadDocumentAsync(
        MultipartFormDataContent content
    )
    {
        return await ErrorHandlingService.TryAsync(async () =>
        {
            TokenService.ApplyTokenToHttpClient(HttpClient);

            var response = await HttpClient.PostAsync("api/documents/upload", content);
            if (!response.IsSuccessStatusCode)
                await HandleErrorResponse(response);
            return await response.Content.ReadFromJsonAsync<DocumentDto>();
        });
    }

    public async Task<ResultModel<List<DocumentTypeDto>>> GetAllDocumentTypesAsync()
    {
        return await GetAsync<List<DocumentTypeDto>>("api/documenttypes");
    }

    public async Task<ResultModel<ProjectTypeDto>> CreateProjectTypeAsync(
        ProjectTypeDto newProjectType
    )
    {
        return await PostAsync<ProjectTypeDto>("api/projecttypes", newProjectType);
    }

    public async Task<ResultModel<ProjectDto>> AddTopicsToProjectAsync(
        Guid projectId,
        List<TopicDto> topics
    )
    {
        var projectResult = await GetAsync<ProjectDto>("api/projects", projectId);
        if (!projectResult.IsSuccess)
            return projectResult;

        var project = projectResult.Data;
        project.Topics = topics;
        return await UpdateProjectAsync(projectId, project);
    }

    public async Task<ResultModel<DocumentTypeDto>> CreateDocumentTypeAsync(
        DocumentTypeDto documentType
    )
    {
        return await PostAsync<DocumentTypeDto>("api/documenttypes", documentType);
    }
}
