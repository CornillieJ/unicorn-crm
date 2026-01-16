using Wx1.Unicorn.Blazor.Models.Pm;

namespace Wx1.Unicorn.Blazor.Services.Api.Interfaces;

public interface IPMApiService
{
    // Event
    Task<List<EventModel>> GetAllEventsAsync();
    Task<EventModel> GetEventAsync(Guid eventId);
    Task<EventModel> CreateEventAsync(EventModel eventModel);
    Task<EventModel> UpdateEventAsync(Guid eventId, EventModel eventModel);
    Task<bool> DeleteEventAsync(Guid eventId);

    // Meeting
    Task<List<MeetingModel>> GetAllMeetingsAsync();
    Task<List<MeetingModel>> GetMeetingsByEventAsync(Guid eventId);
    Task<MeetingModel> GetMeetingAsync(Guid meetingId);
    Task<MeetingModel> CreateMeetingAsync(MeetingModel meetingModel);
    Task<MeetingModel> UpdateMeetingAsync(Guid meetingId, MeetingModel meetingModel);
    Task<bool> DeleteMeetingAsync(Guid meetingId);

    // MeetingType
    Task<List<MeetingTypeModel>> GetAllMeetingTypesAsync();
    Task<MeetingTypeModel> CreateMeetingTypeAsync(MeetingTypeModel meetingTypeModel);
    Task<bool> DeleteMeetingTypeAsync(Guid meetingTypeId);

    // MeetingRoom
    Task<List<MeetingRoomModel>> GetAllMeetingRoomsAsync();

    // Project
    Task<List<ProjectModel>> GetAllProjectsAsync();
    Task<ProjectModel> GetProjectAsync(Guid projectId);
    Task<ProjectModel> CreateProjectAsync(ProjectModel projectModel);
    Task<ProjectModel> UpdateProjectAsync(Guid projectId, ProjectModel projectModel);
    Task<bool> DeleteProjectAsync(Guid projectId);
    Task<ProjectModel> AddTopicsToProjectAsync(Guid projectId, List<TopicModel> topics);

    // ProjectType
    Task<List<ProjectTypeModel>> GetAllProjectTypesAsync();
    Task<ProjectTypeModel> CreateProjectTypeAsync(ProjectTypeModel projectTypeModel);
    Task<bool> DeleteProjectTypeAsync(Guid projectTypeId);

    // Session
    Task<SessionModel> GetSessionAsync(Guid id);
    Task<List<SessionModel>> GetSessionsByIdsAsync(List<Guid> sessionIds);
    Task<SessionModel> CreateSessionAsync(SessionModel sessionModel);
    Task<SessionModel> UpdateSessionAsync(Guid sessionId, SessionModel sessionModel);
    Task<bool> DeleteSessionAsync(Guid sessionId);

    // SessionType
    Task<List<SessionTypeModel>> GetAllSessionTypesAsync();
    Task<SessionTypeModel> CreateSessionTypeAsync(SessionTypeModel sessionTypeModel);
    Task<bool> DeleteSessionTypeAsync(Guid sessionTypeId);

    // ProgressStatus
    Task<List<ProgressStatusModel>> GetAllProgressStatusesAsync();
    Task<List<ProgressStatusModel>> GetAllProjectStatusesAsync();
    Task<ProgressStatusModel> CreateProgressStatusAsync(ProgressStatusModel progressStatusModel);

    // RequestStatus
    Task<List<RequestStatusModel>> GetAllRequestStatusesAsync();
    Task<RequestStatusModel> CreateRequestStatusAsync(RequestStatusModel requestStatusModel);

    // Topic
    Task<List<TopicModel>> GetAllTopicsAsync();
    Task<TopicModel> CreateTopicAsync(TopicModel topicModel);

    // ClassificationLevel
    Task<List<ClassificationLevelModel>> GetAllClassificationLevelsAsync();

    // SecurityLevel
    Task<List<SecurityLevelModel>> GetAllSecurityLevelsAsync();

    // Document
    Task<DocumentModel> UploadDocumentAsync(MultipartFormDataContent content);
    Task<bool> DeleteDocumentAsync(Guid documentId);

    // DocumentType
    Task<List<DocumentTypeModel>> GetAllDocumentTypesAsync();
    Task<DocumentTypeModel> CreateDocumentTypeAsync(DocumentTypeModel documentTypeModel);
    Task<bool> DeleteDocumentTypeAsync(Guid documentTypeId);
}

