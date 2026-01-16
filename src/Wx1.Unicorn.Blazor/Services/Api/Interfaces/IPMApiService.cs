using Wx1.Unicorn.Blazor.Models.Pm;

namespace Wx1.Unicorn.Blazor.Services.Api.Interfaces;

public interface IPMApiService
{
    Task<List<EventModel>> GetAllEventsAsync();
    Task<EventModel> GetEventAsync(Guid eventId);
    Task<EventModel> CreateEventAsync(EventModel eventModel);
    Task<EventModel> UpdateEventAsync(Guid eventId, EventModel eventModel);
    Task<bool> DeleteEventAsync(Guid eventId);
    
    Task<List<MeetingModel>> GetAllMeetingsAsync();
    Task<List<MeetingModel>> GetMeetingsByEventAsync(Guid eventId);
    Task<MeetingModel> GetMeetingAsync(Guid meetingId);
    Task<MeetingModel> CreateMeetingAsync(MeetingModel meetingModel);
    Task<MeetingModel> UpdateMeetingAsync(Guid meetingId, MeetingModel meetingModel);
    Task<bool> DeleteMeetingAsync(Guid meetingId);
    
    Task<ProjectModel> GetProjectAsync(Guid projectId);
    Task<List<ProjectModel>> GetAllProjectsAsync(); 
    Task<ProjectModel> CreateProjectAsync(ProjectModel projectModel);
    Task<ProjectModel> UpdateProjectAsync(Guid projectId, ProjectModel projectModel);
    Task<bool> DeleteProjectAsync(Guid projectId);
    
    Task<SessionModel> GetSessionAsync(Guid id);
    Task<List<SessionModel>> GetSessionsByIdsAsync(List<Guid> sessionIds);
    Task<SessionModel> CreateSessionAsync(SessionModel sessionModel);
    Task<SessionModel> UpdateSessionAsync(Guid sessionId, SessionModel sessionModel);
    Task<bool> DeleteSessionAsync(Guid sessionId);
    
    // Type methods
    Task<List<SessionTypeModel>> GetAllSessionTypesAsync();
    Task<SessionTypeModel> CreateSessionTypeAsync(SessionTypeModel sessionTypeModel);
    Task<List<ProgressStatusModel>> GetAllProgressStatusesAsync();
    Task<ProgressStatusModel> CreateProgressStatusAsync(ProgressStatusModel progressStatusModel);
    Task<List<RequestStatusModel>> GetAllRequestStatusesAsync();
    Task<RequestStatusModel> CreateRequestStatusAsync(RequestStatusModel requestStatusModel);
    Task<List<MeetingTypeModel>> GetAllMeetingTypesAsync();
    Task<List<ProjectTypeModel>> GetAllProjectTypesAsync();
    Task<List<ProgressStatusModel>> GetAllProjectStatusesAsync();
    Task<List<TopicModel>> GetAllTopicsAsync();
    Task<TopicModel> CreateTopicAsync(TopicModel topicModel);
    Task<List<MeetingRoomModel>> GetAllMeetingRoomsAsync();
    Task<MeetingTypeModel> CreateMeetingTypeAsync(MeetingTypeModel meetingTypeModel);
    Task<List<ClassificationLevelModel>> GetAllClassificationLevelsAsync();
    Task<List<SecurityLevelModel>> GetAllSecurityLevelsAsync();
    Task<bool> DeleteDocumentAsync(Guid documentId);
    Task<DocumentModel> UploadDocumentAsync(MultipartFormDataContent content);
    Task<DocumentTypeModel> CreateDocumentTypeAsync(DocumentTypeModel documentTypeModel);
    Task<List<DocumentTypeModel>> GetAllDocumentTypesAsync();
    Task<ProjectTypeModel> CreateProjectTypeAsync(ProjectTypeModel projectTypeModel);
    Task<ProjectModel> AddTopicsToProjectAsync(Guid projectId, List<TopicModel> topics);
}

