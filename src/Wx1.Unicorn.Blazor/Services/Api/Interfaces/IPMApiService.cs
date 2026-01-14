using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Blazor.Services.Api.Interfaces;

public interface IPMApiService
{
    Task<ResultModel<List<EventDto>>> GetAllEventsAsync();
    Task<ResultModel<EventDto>> GetEventAsync(Guid eventId);
    Task<ResultModel<EventDto>> CreateEventAsync(EventDto eventDto);
    Task<ResultModel<EventDto>> UpdateEventAsync(Guid eventId, EventDto eventDto);
    Task<ResultModel<bool>> DeleteEventAsync(Guid eventId);
    
    Task<ResultModel<List<MeetingDto>>> GetAllMeetingsAsync();
    Task<ResultModel<List<MeetingDto>>> GetMeetingsByEventAsync(Guid eventId);
    Task<ResultModel<MeetingDto>> GetMeetingAsync(Guid meetingId);
    Task<ResultModel<MeetingDto>> CreateMeetingAsync(MeetingDto meetingDto);
    Task<ResultModel<MeetingDto>> UpdateMeetingAsync(Guid meetingId, MeetingDto meetingDto);
    Task<ResultModel<bool>> DeleteMeetingAsync(Guid meetingId);
    
    Task<ResultModel<ProjectDto>> GetProjectAsync(Guid projectId);
    Task<ResultModel<List<ProjectDto>>> GetAllProjectsAsync(); 
    Task<ResultModel<ProjectDto>> CreateProjectAsync(ProjectDto projectDto);
    Task<ResultModel<ProjectDto>> UpdateProjectAsync(Guid projectId, ProjectDto projectDto);
    Task<ResultModel<bool>> DeleteProjectAsync(Guid projectId);
    
    Task<ResultModel<SessionDto>> GetSessionAsync(Guid id);
    Task<ResultModel<List<SessionDto>>> GetSessionsByIdsAsync(List<Guid> sessionIds);
    Task<ResultModel<SessionDto>> CreateSessionAsync(SessionDto sessionDto);
    Task<ResultModel<SessionDto>> UpdateSessionAsync(Guid sessionId, SessionDto sessionDto);
    Task<ResultModel<bool>> DeleteSessionAsync(Guid sessionId);
    
    // Type methods
    Task<ResultModel<List<SessionTypeDto>>> GetAllSessionTypesAsync();
    Task<ResultModel<SessionTypeDto>> CreateSessionTypeAsync(SessionTypeDto sessionTypeDto);
    Task<ResultModel<List<ProgressStatusDto>>> GetAllProgressStatusesAsync();
    Task<ResultModel<ProgressStatusDto>> CreateProgressStatusAsync(ProgressStatusDto progressStatusDto);
    Task<ResultModel<List<RequestStatusDto>>> GetAllRequestStatusesAsync();
    Task<ResultModel<RequestStatusDto>> CreateRequestStatusAsync(RequestStatusDto requestStatusDto);
    Task<ResultModel<List<MeetingTypeDto>>> GetAllMeetingTypesAsync();
    Task<ResultModel<List<ProjectTypeDto>>> GetAllProjectTypesAsync();
    Task<ResultModel<List<ProgressStatusDto>>> GetAllProjectStatusesAsync();
    Task<ResultModel<List<TopicDto>>> GetAllTopicsAsync();
    Task<ResultModel<TopicDto>> CreateTopicAsync(TopicDto topicDto);
    Task<ResultModel<List<MeetingRoomDto>>> GetAllMeetingRoomsAsync();
    Task<ResultModel<MeetingTypeDto>> CreateMeetingTypeAsync(MeetingTypeDto meetingTypeDto);
    Task<ResultModel<List<ClassificationLevelDto>>> GetAllClassificationLevelsAsync();
    Task<ResultModel<List<SecurityLevelDto>>> GetAllSecurityLevelsAsync();
    Task<ResultModel<bool>> DeleteDocumentAsync(Guid documentId);
    Task<ResultModel<DocumentDto>> UploadDocumentAsync(MultipartFormDataContent content);
    Task<ResultModel<DocumentTypeDto>> CreateDocumentTypeAsync(DocumentTypeDto documentType);
    Task<ResultModel<List<DocumentTypeDto>>> GetAllDocumentTypesAsync();
    Task<ResultModel<ProjectTypeDto>> CreateProjectTypeAsync(ProjectTypeDto newProjectType);
    Task<ResultModel<ProjectDto>> AddTopicsToProjectAsync(Guid projectId, List<TopicDto> topics);
}
