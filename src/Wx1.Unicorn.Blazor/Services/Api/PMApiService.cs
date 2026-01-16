using MapsterMapper;
using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Blazor.Exceptions;
using Wx1.Unicorn.Blazor.Extensions;
using Wx1.Unicorn.Blazor.Helpers;
using Wx1.Unicorn.Blazor.Models.Pm;
using Wx1.Unicorn.Blazor.Services.Api.Interfaces;

namespace Wx1.Unicorn.Blazor.Services.Api;

public class PMApiService : ApiService, IPMApiService
{
    private readonly IMapper _mapper;

    public PMApiService(HttpClient httpClient, ITokenService tokenService, IMapper mapper)
        : base(httpClient, tokenService)
    {
        _mapper = mapper;
    }

    #region Event

    public async Task<List<EventModel>> GetAllEventsAsync()
    {
        var result = await GetAsync<List<EventDto>>("api/events");
        return _mapper.Map<List<EventDto>, List<EventModel>>(result.Data);
    }

    public async Task<EventModel> GetEventAsync(Guid eventId)
    {
        var result = await GetAsync<EventDto>("api/events", eventId);
        return _mapper.Map<EventDto, EventModel>(result.Data);
    }

    public async Task<EventModel> CreateEventAsync(EventModel eventModel)
    {
        var eventDto = _mapper.Map<EventModel, EventDto>(eventModel);
        var result = await PostAsync<EventDto>("api/events", eventDto);
        return _mapper.Map<EventDto, EventModel>(result.Data);
    }

    public async Task<EventModel> UpdateEventAsync(Guid eventId, EventModel eventModel)
    {
        eventModel.Id = eventId;
        var eventDto = _mapper.Map<EventModel, EventDto>(eventModel);
        var result = await PutAsync<EventDto>("api/events", eventDto);
        return _mapper.Map<EventDto, EventModel>(result.Data);
    }

    public async Task<bool> DeleteEventAsync(Guid eventId)
    {
        var result = await DeleteAsync("api/events", eventId);
        return result.IsSuccess;
    }

    #endregion

    #region Meeting

    public async Task<List<MeetingModel>> GetAllMeetingsAsync()
    {
        var result = await GetAsync<List<MeetingDto>>("api/meetings");
        return _mapper.Map<List<MeetingDto>, List<MeetingModel>>(result.Data);
    }

    public async Task<List<MeetingModel>> GetMeetingsByEventAsync(Guid eventId)
    {
        var result = await GetAsync<List<MeetingDto>>($"api/events/{eventId}/meetings");
        return _mapper.Map<List<MeetingDto>, List<MeetingModel>>(result.Data);
    }

    public async Task<MeetingModel> GetMeetingAsync(Guid meetingId)
    {
        var result = await GetAsync<MeetingDto>("api/meetings", meetingId);
        return _mapper.Map<MeetingDto, MeetingModel>(result.Data);
    }

    public async Task<MeetingModel> CreateMeetingAsync(MeetingModel meetingModel)
    {
        var meetingDto = _mapper.Map<MeetingModel, MeetingDto>(meetingModel);
        var result = await PostAsync<MeetingDto>("api/meetings", meetingDto);
        return _mapper.Map<MeetingDto, MeetingModel>(result.Data);
    }

    public async Task<MeetingModel> UpdateMeetingAsync(Guid meetingId, MeetingModel meetingModel)
    {
        meetingModel.Id = meetingId;
        var meetingDto = _mapper.Map<MeetingModel, MeetingDto>(meetingModel);
        var result = await PutAsync<MeetingDto>("api/meetings", meetingDto);
        return _mapper.Map<MeetingDto, MeetingModel>(result.Data);
    }

    public async Task<bool> DeleteMeetingAsync(Guid meetingId)
    {
        var result = await DeleteAsync("api/meetings", meetingId);
        return result.IsSuccess;
    }

    #endregion

    #region MeetingType

    public async Task<List<MeetingTypeModel>> GetAllMeetingTypesAsync()
    {
        var result = await GetAsync<List<MeetingTypeDto>>("api/meetingtypes");
        return _mapper.Map<List<MeetingTypeDto>, List<MeetingTypeModel>>(result.Data);
    }

    public async Task<MeetingTypeModel> CreateMeetingTypeAsync(MeetingTypeModel meetingTypeModel)
    {
        var meetingTypeDto = _mapper.Map<MeetingTypeModel, MeetingTypeDto>(meetingTypeModel);
        var result = await PostAsync<MeetingTypeDto>("api/meetingtypes", meetingTypeDto);
        return _mapper.Map<MeetingTypeDto, MeetingTypeModel>(result.Data);
    }

    public async Task<bool> DeleteMeetingTypeAsync(Guid meetingTypeId)
    {
        var result = await DeleteAsync("api/meetingtypes", meetingTypeId);
        return result.IsSuccess;
    }

    #endregion

    #region MeetingRoom

    public async Task<List<MeetingRoomModel>> GetAllMeetingRoomsAsync()
    {
        var result = await GetAsync<List<MeetingRoomDto>>("api/meetingrooms");
        return _mapper.Map<List<MeetingRoomDto>, List<MeetingRoomModel>>(result.Data);
    }

    #endregion

    #region Project

    public async Task<List<ProjectModel>> GetAllProjectsAsync()
    {
        var result = await GetAsync<List<ProjectDto>>("api/projects");
        return _mapper.Map<List<ProjectDto>, List<ProjectModel>>(result.Data);
    }

    public async Task<ProjectModel> GetProjectAsync(Guid projectId)
    {
        var result = await GetAsync<ProjectDto>("api/projects", projectId);
        return _mapper.Map<ProjectDto, ProjectModel>(result.Data);
    }

    public async Task<ProjectModel> CreateProjectAsync(ProjectModel projectModel)
    {
        var projectDto = _mapper.Map<ProjectModel, ProjectDto>(projectModel);
        var result = await PostAsync<ProjectDto>("api/projects", projectDto);
        return _mapper.Map<ProjectDto, ProjectModel>(result.Data);
    }

    public async Task<ProjectModel> UpdateProjectAsync(Guid projectId, ProjectModel projectModel)
    {
        projectModel.Id = projectId;
        var projectDto = _mapper.Map<ProjectModel, ProjectDto>(projectModel);
        var result = await PutAsync<ProjectDto>("api/projects", projectDto);
        return _mapper.Map<ProjectDto, ProjectModel>(result.Data);
    }

    public async Task<bool> DeleteProjectAsync(Guid projectId)
    {
        var result = await DeleteAsync("api/projects", projectId);
        return result.IsSuccess;
    }

    public async Task<ProjectModel> AddTopicsToProjectAsync(Guid projectId, List<TopicModel> topics)
    {
        var result = await GetAsync<ProjectDto>("api/projects", projectId);
        var project = _mapper.Map<ProjectDto, ProjectModel>(result.Data);
        project.Topics = topics;
        return await UpdateProjectAsync(projectId, project);
    }

    #endregion

    #region ProjectType

    public async Task<List<ProjectTypeModel>> GetAllProjectTypesAsync()
    {
        var result = await GetAsync<List<ProjectTypeDto>>("api/projecttypes");
        return _mapper.Map<List<ProjectTypeDto>, List<ProjectTypeModel>>(result.Data);
    }

    public async Task<ProjectTypeModel> CreateProjectTypeAsync(ProjectTypeModel projectTypeModel)
    {
        var projectTypeDto = _mapper.Map<ProjectTypeModel, ProjectTypeDto>(projectTypeModel);
        var result = await PostAsync<ProjectTypeDto>("api/projecttypes", projectTypeDto);
        return _mapper.Map<ProjectTypeDto, ProjectTypeModel>(result.Data);
    }

    public async Task<bool> DeleteProjectTypeAsync(Guid projectTypeId)
    {
        var result = await DeleteAsync("api/projecttypes", projectTypeId);
        return result.IsSuccess;
    }

    #endregion

    #region Session

    public async Task<SessionModel> GetSessionAsync(Guid id)
    {
        var result = await GetAsync<SessionDto>($"api/sessions/{id}");
        return _mapper.Map<SessionDto, SessionModel>(result.Data);
    }

    public async Task<List<SessionModel>> GetSessionsByIdsAsync(List<Guid> sessionIds)
    {
        if (sessionIds == null || sessionIds.Count == 0)
            return new List<SessionModel>();

        var queryString = string.Join("&", sessionIds.Select(id => $"ids={id}"));
        var result = await GetAsync<List<SessionDto>>($"api/sessions?{queryString}");
        return _mapper.Map<List<SessionDto>, List<SessionModel>>(result.Data);
    }

    public async Task<SessionModel> CreateSessionAsync(SessionModel sessionModel)
    {
        var sessionDto = _mapper.Map<SessionModel, SessionDto>(sessionModel);
        var result = await PostAsync<SessionDto>("api/sessions", sessionDto);
        return _mapper.Map<SessionDto, SessionModel>(result.Data);
    }

    public async Task<SessionModel> UpdateSessionAsync(Guid sessionId, SessionModel sessionModel)
    {
        sessionModel.Id = sessionId;
        var sessionDto = _mapper.Map<SessionModel, SessionDto>(sessionModel);
        var result = await PutAsync<SessionDto>("api/sessions", sessionDto);
        return _mapper.Map<SessionDto, SessionModel>(result.Data);
    }

    public async Task<bool> DeleteSessionAsync(Guid sessionId)
    {
        var result = await DeleteAsync("api/sessions", sessionId);
        return result.IsSuccess;
    }

    #endregion

    #region SessionType

    public async Task<List<SessionTypeModel>> GetAllSessionTypesAsync()
    {
        var result = await GetAsync<List<SessionTypeDto>>("api/sessiontypes");
        return _mapper.Map<List<SessionTypeDto>, List<SessionTypeModel>>(result.Data);
    }

    public async Task<SessionTypeModel> CreateSessionTypeAsync(SessionTypeModel sessionTypeModel)
    {
        var sessionTypeDto = _mapper.Map<SessionTypeModel, SessionTypeDto>(sessionTypeModel);
        var result = await PostAsync<SessionTypeDto>("api/sessiontypes", sessionTypeDto);
        return _mapper.Map<SessionTypeDto, SessionTypeModel>(result.Data);
    }

    public async Task<bool> DeleteSessionTypeAsync(Guid sessionTypeId)
    {
        var result = await DeleteAsync("api/sessiontypes", sessionTypeId);
        return result.IsSuccess;
    }

    #endregion

    #region ProgressStatus

    public async Task<List<ProgressStatusModel>> GetAllProgressStatusesAsync()
    {
        var result = await GetAsync<List<ProgressStatusDto>>("api/progressstatuses");
        return _mapper.Map<List<ProgressStatusDto>, List<ProgressStatusModel>>(result.Data);
    }

    public async Task<List<ProgressStatusModel>> GetAllProjectStatusesAsync()
    {
        var result = await GetAsync<List<ProgressStatusDto>>("api/progressstatuses");
        return _mapper.Map<List<ProgressStatusDto>, List<ProgressStatusModel>>(result.Data);
    }

    public async Task<ProgressStatusModel> CreateProgressStatusAsync(
        ProgressStatusModel progressStatusModel
    )
    {
        var progressStatusDto = _mapper.Map<ProgressStatusModel, ProgressStatusDto>(
            progressStatusModel
        );
        var result = await PostAsync<ProgressStatusDto>("api/progressstatuses", progressStatusDto);
        return _mapper.Map<ProgressStatusDto, ProgressStatusModel>(result.Data);
    }

    #endregion

    #region RequestStatus

    public async Task<List<RequestStatusModel>> GetAllRequestStatusesAsync()
    {
        var result = await GetAsync<List<RequestStatusDto>>("api/requeststatuses");
        return _mapper.Map<List<RequestStatusDto>, List<RequestStatusModel>>(result.Data);
    }

    public async Task<RequestStatusModel> CreateRequestStatusAsync(
        RequestStatusModel requestStatusModel
    )
    {
        var requestStatusDto = _mapper.Map<RequestStatusModel, RequestStatusDto>(
            requestStatusModel
        );
        var result = await PostAsync<RequestStatusDto>("api/requeststatuses", requestStatusDto);
        return _mapper.Map<RequestStatusDto, RequestStatusModel>(result.Data);
    }

    #endregion

    #region Topic

    public async Task<List<TopicModel>> GetAllTopicsAsync()
    {
        var result = await GetAsync<List<TopicDto>>("api/topics");
        return _mapper.Map<List<TopicDto>, List<TopicModel>>(result.Data);
    }

    public async Task<TopicModel> CreateTopicAsync(TopicModel topicModel)
    {
        var topicDto = _mapper.Map<TopicModel, TopicDto>(topicModel);
        var result = await PostAsync<TopicDto>("api/topics", topicDto);
        return _mapper.Map<TopicDto, TopicModel>(result.Data);
    }

    #endregion

    #region ClassificationLevel

    public async Task<List<ClassificationLevelModel>> GetAllClassificationLevelsAsync()
    {
        var result = await GetAsync<List<ClassificationLevelDto>>("api/classificationlevels");
        return _mapper.Map<List<ClassificationLevelDto>, List<ClassificationLevelModel>>(
            result.Data
        );
    }

    #endregion

    #region SecurityLevel

    public async Task<List<SecurityLevelModel>> GetAllSecurityLevelsAsync()
    {
        var result = await GetAsync<List<SecurityLevelDto>>("api/securitylevels");
        return _mapper.Map<List<SecurityLevelDto>, List<SecurityLevelModel>>(result.Data);
    }

    #endregion

    #region Document

    public async Task<DocumentModel> UploadDocumentAsync(MultipartFormDataContent content)
    {
        var result = await ErrorHandlingService.TryAsync(async () =>
        {
            TokenService.ApplyTokenToHttpClient(HttpClient);

            var response = await HttpClient.PostAsync("api/documents/upload", content);
            if (!response.IsSuccessStatusCode)
                await HandleErrorResponse(response);
            return await response.Content.ReadFromJsonAsync<DocumentDto>();
        });
        if (result.IsSuccess)
            return _mapper.Map<DocumentDto, DocumentModel>(result.Data);

        return null;
    }

    public async Task<bool> DeleteDocumentAsync(Guid documentId)
    {
        var result = await DeleteAsync("api/documents", documentId);
        return result.IsSuccess;
    }

    #endregion

    #region DocumentType

    public async Task<List<DocumentTypeModel>> GetAllDocumentTypesAsync()
    {
        var result = await GetAsync<List<DocumentTypeDto>>("api/documenttypes");
        return _mapper.Map<List<DocumentTypeDto>, List<DocumentTypeModel>>(result.Data);
    }

    public async Task<DocumentTypeModel> CreateDocumentTypeAsync(
        DocumentTypeModel documentTypeModel
    )
    {
        var documentTypeDto = _mapper.Map<DocumentTypeModel, DocumentTypeDto>(documentTypeModel);
        var result = await PostAsync<DocumentTypeDto>("api/documenttypes", documentTypeDto);
        return _mapper.Map<DocumentTypeDto, DocumentTypeModel>(result.Data);
    }

    public async Task<bool> DeleteDocumentTypeAsync(Guid documentTypeId)
    {
        var result = await DeleteAsync("api/documenttypes", documentTypeId);
        return result.IsSuccess;
    }

    #endregion
}
